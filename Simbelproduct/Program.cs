
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Simbelproduct.Data;
using Simbelproduct.Resources;
using Simbelproduct.Services.Implementations;
using Simbelproduct.Services.Interfaces;
using System.Globalization;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
//connction to database SqlServer
builder.Services.AddDbContext<ApplicationDbContext>(x =>  x.UseSqlServer(builder.Configuration["ConnectionStrings:dbcontext"]));
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<IProductService ,ProductService>();
builder.Services.AddTransient<IFileService , FileService>();
builder.Services.AddTransient<ICategoryService, CategoryService>();
builder.Services.AddTransient<IHttpContextAccessor , HttpContextAccessor>();
builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
builder.Services.AddSession(options =>
{
    options.IOTimeout = TimeSpan.FromMinutes(5);
    options.IdleTimeout = TimeSpan.FromMinutes(5);
    options.Cookie.Path = "/";
    options.Cookie.IsEssential = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.Name = "SimpleProject";

});
#region Localization
builder.Services.AddControllersWithViews().AddViewLocalization()
    .AddDataAnnotationsLocalization(Options =>
    {
        Options.DataAnnotationLocalizerProvider = (Type, factory) =>
        factory.Create(typeof(SharedResource));
     
    });
builder.Services.AddLocalization(options => options.ResourcesPath = "");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "en-US", "ar_YE" };
    options.SetDefaultCulture("en")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);
});
//select languge
var app = builder.Build();
var supportedCultures = new[] { "en", "ar" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

#endregion



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
#region Localization Middleware
var option = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(option!.Value);

#endregion
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}");

app.Run();
