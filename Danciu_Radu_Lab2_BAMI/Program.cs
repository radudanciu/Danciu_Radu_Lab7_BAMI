using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Danciu_Radu_Lab2_BAMI.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Danciu_Radu_Lab2_BAMIContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Danciu_Radu_Lab2_BAMIContext") ?? throw new InvalidOperationException("Connection string 'Danciu_Radu_Lab2_BAMIContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    DbInitializer.Initialize(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
