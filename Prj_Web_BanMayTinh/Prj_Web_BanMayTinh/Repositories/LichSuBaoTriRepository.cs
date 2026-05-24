using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public interface ILichSuBaoTriRepository
    {
        Task<IEnumerable<LichSuBaoTri>> GetAllAsync();
        Task<LichSuBaoTri> GetByIdAsync(int id);
        Task<LichSuBaoTri> CreateAsync(LichSuBaoTri entity);
        Task<bool> DeleteAsync(int id);
    }

    public class LichSuBaoTriRepository : ILichSuBaoTriRepository
    {
        private readonly ApplicationDbContext _context;

        public LichSuBaoTriRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LichSuBaoTri>> GetAllAsync()
        {
            return await _context.LichSuBaoTris
                .Include(x => x.DangKyBaoTri)
                .ThenInclude(dk => dk.DonHang)
                .Include(x => x.DangKyBaoTri)
                .ThenInclude(dk => dk.SanPham)
                .OrderByDescending(x => x.NgayBaoTri)
                .ToListAsync();
        }

        public async Task<LichSuBaoTri> GetByIdAsync(int id)
        {
            return await _context.LichSuBaoTris
                .Include(x => x.DangKyBaoTri)
                .FirstOrDefaultAsync(x => x.MaLichSu == id);
        }

        public async Task<LichSuBaoTri> CreateAsync(LichSuBaoTri entity)
        {
            _context.LichSuBaoTris.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lichSu = await _context.LichSuBaoTris.FindAsync(id);
            if (lichSu == null)
                return false;

            _context.LichSuBaoTris.Remove(lichSu);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}