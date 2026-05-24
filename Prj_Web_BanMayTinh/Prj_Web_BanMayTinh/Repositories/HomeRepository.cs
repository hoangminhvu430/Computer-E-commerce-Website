
using Humanizer.Localisation;
using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly ApplicationDbContext _db;
        public HomeRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<ThuongHieu>> ThuongHieus()
        {
            return await _db.DbSetThuongHieu.ToListAsync();
        }
        public async Task<IEnumerable<SanPham>> GetSanPhams(string sTerm ="", int thuongHieuId = 0)
        {
            var sanPhamQuery = _db.DbSetSanPham
                .AsNoTracking()
                .Include(x => x.ThuongHieu)
                .Include(x => x.HangTon)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(sTerm))
            {
                sanPhamQuery = sanPhamQuery.Where(b => b.TenSanPham.StartsWith(sTerm.ToLower()));
            }

            if (thuongHieuId > 0)
            {
                sanPhamQuery = sanPhamQuery.Where(b => b.MaThuongHieu == thuongHieuId);
            }

            var sanphams = await sanPhamQuery
                .AsNoTracking()
                .Select(sp => new SanPham
                {
                    MaSanPham = sp.MaSanPham,
                    TenSanPham = sp.TenSanPham,
                    Gia = sp.Gia,
                    MoTa = sp.MoTa,
                    HinhAnh = sp.HinhAnh,
                    TenThuongHieu = sp.ThuongHieu.TenThuongHieu,
                    SoLuong = sp.HangTon == null ? 0 : sp.HangTon.SoLuong
                }).ToListAsync();
            return sanphams;
        }
    }
}
