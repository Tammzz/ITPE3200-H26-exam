using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Service;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// JSON endpoints only, no views. Enums are sent as their names, so the client receives "Clash" instead of 3.
builder.Services.AddControllers(options =>
        /* Field errors are named like the JSON the client sends ("startUtc"), not like the C# properties ("StartUtc").
           This works for DTOs written as classes with properties, like Subapp 1's input models. */
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        // Times are UTC ending in Z in both directions (the API contract's general rules).
        options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter());
        // Times of day are campus times written HH:mm, such as "14:00".
        options.JsonSerializerOptions.Converters.Add(new TimeOfDayConverter());
        // Numbers are sent as numbers ("roomId": 4, not "4"), as the contract's JSON shows them.
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    })
    // A request that doesn't fit its DTO gets the same answer as the services' field errors.
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = InvalidFieldsResponse.Create);
/* The OpenAPI document reads the minimal-API JSON settings, not the controllers' ones above, so they get the same enum
   and number rules. Without this, the document calls enums numbers while the API sends names such as "Public", and
   calls every whole number "a number or a string". */
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});
// Refusals and failures are answered as ProblemDetails, the one error format the client reads.
builder.Services.AddProblemDetails();
// The OpenAPI document at /openapi/v1.json. Scalar shows it in development, and the client's types are generated from it.
builder.Services.AddOpenApi();

builder.Services.AddDbContext<RoomBookingDbContext>(options =>
{
    var dbConnection = new SqliteConnectionStringBuilder(
    builder.Configuration["ConnectionStrings:RoomBookingDbContextConnection"]);
    dbConnection.DataSource = Path.Combine(builder.Environment.ContentRootPath, dbConnection.DataSource);
    options.UseSqlite(dbConnection.ToString()); //Telling it which DbContext it is to connect to, which is specified in appsettings.
});

/* Identity for the accounts, using the RoomBookingDbContext for storing user data. AddIdentityCore sets up no cookie,
so [Authorize] uses the JWT scheme set up below. */
builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        /* Email is the username. Identity's unique username index then also keeps emails unique, ignoring case.
        Email format is checked separately, so the extra username-character restriction is switched off. */
        options.User.RequireUniqueEmail = true;
        options.User.AllowedUserNameCharacters = string.Empty;

        // 15–128 characters with no required character mix. AccountPasswordValidator adds the maximum and the common-password list.
        options.Password.RequiredLength = AccountPasswordRules.MinLength;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredUniqueChars = 1;

        // Five failed sign-ins in a row lock the account's sign-in for five minutes.
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.AllowedForNewUsers = true;

        // No email delivery in the MVP, so accounts are usable straight after registration.
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<RoomBookingDbContext>()
    .AddSignInManager() // AccountService checks passwords with CheckPasswordSignInAsync, which keeps the lockout.
    .AddPasswordValidator<AccountPasswordValidator>();

/* Sign-in is a JWT in the Authorization header (spec 02). The handler checks each token's signature, issuer, audience
and expiry, then AccountSession checks the account behind it. The key is checked here, at startup, so a missing key
stops the API with the README hint instead of failing later. HMAC-SHA256 needs a key of at least 32 bytes. */
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException(
        "Jwt:Key is missing or shorter than 32 bytes. Set it once with the dotnet user-secrets command in the README.");
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.SaveToken = true; // Keeps the token on the request, readable with HttpContext.GetTokenAsync("access_token")
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.Zero // A token ends exactly at its expiry. The default accepts it for 5 more minutes
        };
        // Then the account behind the token: it still exists, its security stamp matches and it has a Student profile.
        options.Events = new JwtBearerEvents { OnTokenValidated = AccountSession.ValidateToken };
    });

// The local common-password list (Data/README.md), loaded once. Startup fails if the file is missing.
builder.Services.AddSingleton(new CommonPasswordList(
    Path.Combine(builder.Environment.ContentRootPath, "Data", "common-passwords.txt")));
builder.Services.TryAddSingleton(TimeProvider.System);

/* Browsers may only call the API from the React client's address (Cors:ClientOrigin in appsettings.json).
The token travels in a header, so cookies and other credentials are not allowed. */
const string ClientPolicy = "Client";
builder.Services.AddCors(options => options.AddPolicy(ClientPolicy, policy => policy
    .WithOrigins(builder.Configuration["Cors:ClientOrigin"]
        ?? throw new InvalidOperationException("Cors:ClientOrigin is missing from appsettings.json."))
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddRateLimiter(options =>
{
    AccountRateLimits.Configure(options);
    InviteSuggestionLimits.Configure(options);
});

builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IParticipantRepository, ParticipantRepository>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IStudentCreationService, StudentCreationService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IStudentProfileService, StudentProfileService>();
builder.Services.AddScoped<IParticipationService, ParticipationService>();
builder.Services.AddScoped<IActivityDiscoveryService, ActivityDiscoveryService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<ICurrentStudentService, CurrentStudentService>();
builder.Services.AddScoped<IBookingAccessService, BookingAccessService>();
builder.Services.AddHostedService<BookingReleaseBackgroundService>();

// Add Serilog logging, configured from appsettings.json and the DI container.
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

var app = builder.Build();

// Every service result needs a status in the shared table before the API starts (the API contract's Results section).
ResultStatus.CheckEveryResultHasAStatus();

// Configure the HTTP request pipeline.
// The request logger comes first, before the exception handler, so every request, a crash included, is logged once.
app.UseSerilogRequestLogging();

if (!app.Environment.IsDevelopment())
{
    // A crash is answered as a ProblemDetails 500. Development shows the detailed error page instead.
    app.UseExceptionHandler();
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

await DBInit.Seed(app);

app.UseHttpsRedirection();
app.UseRouting();

// Before authentication and the rate limiter, so 401 and 429 answers also carry the headers the browser needs to read them.
app.UseCors(ClientPolicy);

app.UseAuthentication();

/* After routing, so each action's limit applies, and after authentication, so the student suggestions can be counted
   per signed-in account. Before authorisation and the controllers, so refused and invalid requests are counted too. */
app.UseRateLimiter();

app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.MapScalarApiReference();    // /scalar
}

app.MapControllers();

app.Run();
