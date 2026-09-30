using Microsoft.EntityFrameworkCore;
using RoomBooking.DAL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<RoomBookingDbContext>(options =>
{
   options.UseSqlite(
builder.Configuration["ConnectionStrings:RoomBookingDbContextConnection"]); //Telling it which DbContext it is to connect to, which is specified in appsettings. 
});

builder.Services.AddScoped<IBookingRepository, BookingRepository>(); 
builder.Services.AddScoped<IRoomRepository, RoomRepository>(); 


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
        DBInit.Seed(app); 

}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
