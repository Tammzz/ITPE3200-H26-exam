using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Service;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Request-carried booking drafts use MVC's built-in Data Protection; no draft/session database is needed.
builder.Services.AddTransient<RoomBooking.Helpers.BookingDraftProtection>();

builder.Services.AddDbContext<RoomBookingDbContext>(options =>
{
    var dbConnection = new SqliteConnectionStringBuilder(
    builder.Configuration["ConnectionStrings:RoomBookingDbContextConnection"]);
    dbConnection.DataSource = Path.Combine(builder.Environment.ContentRootPath, dbConnection.DataSource);
    options.UseSqlite(dbConnection.ToString()); //Telling it which DbContext it is to connect to, which is specified in appsettings. 
});

// Add Identity services for user authentication and authorisation, using the RoomBookingDbContext for storing user data.
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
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
    .AddDefaultTokenProviders()
    .AddPasswordValidator<AccountPasswordValidator>();

// The local common-password list (Data/README.md), loaded once. Startup fails if the file is missing.
builder.Services.AddSingleton(new CommonPasswordList(
    Path.Combine(builder.Environment.ContentRootPath, "Data", "common-passwords.txt")));
builder.Services.TryAddSingleton(TimeProvider.System);

/* Check the security stamp on every request, so logout, password changes and deletion end sessions on all devices at once.
KeepSignInTime carries the original sign-in time across the claims Identity rebuilds during each check. */
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
    options.OnRefreshingPrincipal = AccountSession.KeepSignInTime;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";

    // HTTPS-only, hidden from scripts, and not sent with cross-site form posts.
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;

    // Eight hours from sign-in, never extended by activity. AccountSession also checks the sign-in time on the server.
    options.ExpireTimeSpan = AccountSession.MaxAge;
    options.SlidingExpiration = false;
    options.Events.OnValidatePrincipal = AccountSession.ValidatePrincipal;
});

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

// Configure the HTTP request pipeline.
// The request logger comes first, before the exception handler and the status-code pages, so every request,
// a crash or a 404 included, is logged once, under its own address.
app.UseSerilogRequestLogging();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
}

await DBInit.Seed(app);

// Re-execute failed requests to /Home/Error or /Home/StatusPage, so the controller can log and show them.
app.UseStatusCodePagesWithReExecute("/Home/StatusPage", "?code={0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

/* After routing, so each action's limit applies, and after authentication, so the student suggestions can be counted
   per signed-in account. Before authorisation and MVC, so refused and invalid requests are counted too. */
app.UseRateLimiter();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
