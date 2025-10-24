using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TranMinhHieu_231230780_de01;
using TranMinhHieu_231230780_de01.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<tmhContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("tmhConnection")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/tmhHome/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=tmhHome}/{action=tmhIndex}/{id?}");

app.Run();
