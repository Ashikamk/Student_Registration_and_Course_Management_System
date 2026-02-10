
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scope_India_Projecct.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using Scope_India_Projecct.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Configure DbContext
builder.Services.AddDbContext<MVCDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/ViewPages/Login";       // Redirect when not logged in
        options.LogoutPath = "/ViewPages/Logout";     // Redirect after logout
        options.AccessDeniedPath = "/ViewPages/Login"; // Redirect when access denied
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// Configure Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Seed courses if not exists
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MVCDbContext>();

    if (!context.Courses.Any())
    {
        context.Courses.AddRange(
            new Course { CourseName = "ASP.NET Core", Duration = "6 Months", Fee = 50000 },
            new Course { CourseName = "Python", Duration = "5 Months", Fee = 30500 },
            new Course { CourseName = "Data Science", Duration = "7 Months", Fee = 25000 },
            new Course { CourseName = "Digital Marketing Pro", Duration = "3 Months", Fee = 22500 },
            new Course { CourseName = "Cloud Computing & DevOps", Duration = "5 Months", Fee = 41000 },
            new Course { CourseName = "Full Stack Web Development", Duration = "8 Months", Fee = 55000 },
            new Course { CourseName = "Mobile App Development", Duration = "7 Months", Fee = 48000 },
            new Course { CourseName = "Cybersecurity Expert", Duration = "9 Months", Fee = 62000 },
            new Course { CourseName = "Java", Duration = "7 Months", Fee = 60000 }
        );
        context.SaveChanges();
    }
}

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔑 Authentication & Authorization must come BEFORE Session
app.UseAuthentication();
app.UseAuthorization();

// ✅ Session should be placed after routing but before endpoints
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
