using Microsoft.EntityFrameworkCore;
using PortfolyoDbContext;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString(name: "DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
}

builder.Services.AddDbContext<PortfolyoDbContext.PortfolyoDbContext>(options =>
{
    _ = options.UseSqlServer(connectionString);
});

var app = builder.Build();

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
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

//program.cs --> proje çalýþtýrma dosyasýdýr. Web uygulamasýnýn yapýlandýrýlmasý ve baþlatýlmasý için kullanýlýr.

//proje açýldýðýnda veritabaný baðlantýsý kurulur, gerekli servisler eklenir ve uygulama istekleri dinlemeye baþlar.

//dbcontext eklenir, controllerlar ve viewlar yapýlandýrýlýr.
