using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Prj_Web_BanMayTinh;
using Prj_Web_BanMayTinh.Data;
using Prj_Web_BanMayTinh.Shared;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<IdentityUser,IdentityRole>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();
builder.Services.AddTransient<IHomeRepository, HomeRepository>();
builder.Services.AddTransient<IGioHangRepository, GioHangRepository>();
builder.Services.AddTransient<IUserOrderRepository, UserOrderRepository>();
builder.Services.AddTransient<IStockRepository, StockRepository>();
builder.Services.AddTransient<IThuongHieuRepository, ThuongHieuRepository>();
builder.Services.AddTransient<IFileService, FileService>();
builder.Services.AddTransient<ISanPhamRepository, SanPhamRepository>();
builder.Services.AddTransient<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IChiTietSanPhamRepository, ChiTietSanPhamRepository>();
builder.Services.AddScoped<IGoiBaoTriRepository, GoiBaoTriRepository>();
builder.Services.AddScoped<IDangKyBaoTriRepository, DangKyBaoTriRepository>();

builder.Services.AddScoped<ILichSuBaoTriRepository, LichSuBaoTriRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();
using(var scope = app.Services.CreateScope()) 
{
    await DataSeed.KhoiTaoDuLieuMacDinh(scope.ServiceProvider);
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
