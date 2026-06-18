using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.BLL.Managers.Concretes;
using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.DAL.Repositories.Concretes;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<VehicleCompareContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MyConnection"));
});

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Auth/Login";
        options.LogoutPath = "/Admin/Auth/Logout";
        options.AccessDeniedPath = "/Admin/Auth/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<IVehicleTypeRepository, VehicleTypeRepository>();
builder.Services.AddScoped<IVehicleModelRepository, VehicleModelRepository>();
builder.Services.AddScoped<IVehicleVersionRepository, VehicleVersionRepository>();
builder.Services.AddScoped<ISpecificationCategoryRepository, SpecificationCategoryRepository>();
builder.Services.AddScoped<ISpecificationDefinitionRepository, SpecificationDefinitionRepository>();
builder.Services.AddScoped<IVehicleSpecificationValueRepository, VehicleSpecificationValueRepository>();

builder.Services.AddScoped<IBrandManager, BrandManager>();
builder.Services.AddScoped<IVehicleTypeManager, VehicleTypeManager>();
builder.Services.AddScoped<IVehicleModelManager, VehicleModelManager>();
builder.Services.AddScoped<IVehicleVersionManager, VehicleVersionManager>();
builder.Services.AddScoped<ISpecificationCategoryManager, SpecificationCategoryManager>();
builder.Services.AddScoped<ISpecificationDefinitionManager, SpecificationDefinitionManager>();
builder.Services.AddScoped<IVehicleSpecificationValueManager, VehicleSpecificationValueManager>();

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// HTTP kullandýðýn için þimdilik kapalý kalsýn.
// app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();