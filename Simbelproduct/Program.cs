
using Microsoft.EntityFrameworkCore;
using Simbelproduct.Data;
using Simbelproduct.Services.Implementations;
using Simbelproduct.Services.Interfaces;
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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}");

app.Run();
