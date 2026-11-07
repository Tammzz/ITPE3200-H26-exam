using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RoomBooking.DAL;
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
    .AddIdentity<IdentityUser, IdentityRole>() 
    .AddEntityFrameworkStores<RoomBookingDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IBookingRepository, BookingRepository>(); 
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IParticipantRepository, ParticipantRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IStudentCreationService, StudentCreationService>();
builder.Services.AddScoped<IParticipationService, ParticipationService>();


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

DBInit.Seed(app);  

// Re-execute failed requests to /Home/Error or /Home/StatusPage, so the controller can log and show them.
app.UseStatusCodePagesWithReExecute("/Home/StatusPage", "?code={0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
