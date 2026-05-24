using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Prj_Web_BanMayTinh.Models;

namespace Prj_Web_BanMayTinh.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ChiTietDonHang> DbSetChiTietDonHang { get; set; }
        public DbSet<ChiTietGioHang> DbSetChiTietGioHang { get; set; }
        public DbSet<DonHang> DbSetDonHang { get; set; }
        public DbSet<GioHang> DbSetGioHang { get; set; }
        public DbSet<SanPham> DbSetSanPham { get; set; }
        public DbSet<ThuongHieu> DbSetThuongHieu { get; set; }
        public DbSet<TrangThaiDonHang> TrangThaiDonHang { get; set; }
        public DbSet<HangTon> DbSetHangTon { get; set; }
        public DbSet<TopNSoldSanPhamModel> TopNSoldSanPhamModel { get; set; }
        public DbSet<ChiTietSanPham> ChiTietSanPhams { get; set; }
        public DbSet<GoiBaoTri> GoiBaoTris { get; set; }
        public DbSet<DangKyBaoTri> DangKyBaoTris { get; set; }
       
        public DbSet<LichSuBaoTri> LichSuBaoTris { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TopNSoldSanPhamModel>().HasNoKey();
            // Decimal precision
            modelBuilder.Entity<GoiBaoTri>()
                .Property(g => g.Gia)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LichSuBaoTri>()
                .Property(l => l.ChiPhi)
                .HasPrecision(18, 2);

            // LichSuBaoTri FK -> DangKyBaoTri
            modelBuilder.Entity<LichSuBaoTri>()
                .HasOne(l => l.DangKyBaoTri)
                .WithMany(d => d.LichSuBaoTris)
                .HasForeignKey(l => l.MaDK)
                .OnDelete(DeleteBehavior.Restrict); // Không cascade

            // LichSuBaoTri FK -> BaoTriMacDinh
          
        }
    }
}
