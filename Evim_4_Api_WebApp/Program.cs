using Evim_4_Api_WebApp.Data;
using Evim_4_Api_WebApp.Identity;
using Evim_4_Api_WebApp.IRepositories;
using Evim_4_Api_WebApp.IServices;
using Evim_4_Api_WebApp.Mapping;
using Evim_4_Api_WebApp.Repositories;
using Evim_4_Api_WebApp.Services;
using Evim_4_Api_WebApp.StartExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);




// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddControllers().AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<Evim4DbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnStr"))
);


builder.Services.AddScoped<INHoodRepository, NHoodRepository>();
builder.Services.AddScoped<ISituationRepository, SituationRepository>();
builder.Services.AddScoped<IVarietyRepository, VarietyRepository>();
builder.Services.AddScoped<INHoodService, NHoodService>();
builder.Services.AddScoped<ISituationService, SituationService>();
builder.Services.AddScoped<IVarietyService, VarietyService>();
builder.Services.AddScoped<IImageUrlRepository, ImageUrlRepository>();
builder.Services.AddScoped<IImageUrlService, ImageUrlService>();
builder.Services.AddScoped<IHomeListRepository, HomeListRepository>();
builder.Services.AddScoped<IHomeListService, HomeListService>();
builder.Services.AddScoped<IHomeSaleService, HomeSaleService>();
builder.Services.AddScoped<IHomeSaleRepository, HomeSaleRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IBuildingRepository, BuildingRepository>();
builder.Services.AddScoped<IBuildingService, BuildingService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped(typeof(IAccountService), typeof(AccountService));
builder.Services.AddScoped<IAccountService, AccountService>();
//builder.Services.AddHttpContextAccessor();



builder.Services.AddAutoMapper(typeof(MappingProfile));

// JWT ayarlarýný uygulayýn
builder.Services.AddJwtSettings(builder.Configuration);


builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<Evim4DbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddCors(cors => cors.AddDefaultPolicy(cors => cors.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));


var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    /*app.UseDeveloperExceptionPage();*/ //Geliþtirme ortamýnda hata verirse detaylý hata sayfasýnýn açýlmasýný saðlar.
}

app.MapStaticAssets();
app.UseCors();
app.UseHttpsRedirection();
app.UseRouting();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
