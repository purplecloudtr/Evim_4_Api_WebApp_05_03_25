using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Identity;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;
using Evim_4_Api_WebApp.Repositories;
using Evim_4_Api_WebApp.Services;
using Evim_4_MVC_WebApp.Mapping;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient();

builder.Services.AddMvc();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddDbContext<Evim4DbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("ConnStr")));
builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<Evim4DbContext>().AddDefaultTokenProviders();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IHomeListService, HomeListService>();
builder.Services.AddScoped<ISituationService, SituationService>();
builder.Services.AddScoped<ISituationRepository, SituationRepository>();
builder.Services.AddScoped<IHomeListRepository, HomeListRepository>();
builder.Services.AddScoped<IAuthService, AuthService>(); // IAuthService'i ekle
builder.Services.AddHttpContextAccessor();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.   IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapStaticAssets();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
          );




app.Run();
