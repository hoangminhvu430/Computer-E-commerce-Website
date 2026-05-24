using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public interface ISanPhamRepository
    {
        Task AddSanPham(SanPham sp);
        Task UpdateSanPham(SanPham sp);
        Task DeleteSanPham(SanPham sp);
        Task<SanPham?> GetSanPhamById(int id);
        Task<IEnumerable<SanPham>> GetSanPhams();
        Task<IEnumerable<SanPham>> GetSanPhamTheoDonHang(int maDonHang);
    }
    public class SanPhamRepository : ISanPhamRepository
    {
        private readonly ApplicationDbContext _context;
        public SanPhamRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddSanPham(SanPham sp)
        {
            _context.DbSetSanPham.Add(sp);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSanPham(SanPham sp)
        {
            _context.DbSetSanPham.Update(sp);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSanPham(SanPham sp)
        {
            _context.DbSetSanPham.Remove(sp);
            await _context.SaveChangesAsync();
        }

        public async Task<SanPham?> GetSanPhamById(int id) => await _context.DbSetSanPham.FindAsync(id);

        public async Task<IEnumerable<SanPham>> GetSanPhams() => await _context.DbSetSanPham.Include(a => a.ThuongHieu).ToListAsync();
        public async Task<IEnumerable<SanPham>> GetSanPhamTheoDonHang(int maDonHang)
        {
            return await _context.DbSetChiTietDonHang
                .Where(x => x.MaDonHang == maDonHang)
                .Select(x => x.SanPham)
                .ToListAsync();
        }
    }
}
