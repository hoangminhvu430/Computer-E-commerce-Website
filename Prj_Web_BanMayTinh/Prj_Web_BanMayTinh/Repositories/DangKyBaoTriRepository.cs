using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public interface IDangKyBaoTriRepository 
    {
        Task<IEnumerable<DangKyBaoTri>> GetAllAsync();
        Task<DangKyBaoTri> GetByIdAsync(int id);
        Task CreateAsync(DangKyBaoTri entity);
        Task UpdateAsync(DangKyBaoTri entity);
        Task DeleteAsync(int id);
    }
    public class DangKyBaoTriRepository : IDangKyBaoTriRepository
    {
        private readonly ApplicationDbContext _context;

        public DangKyBaoTriRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DangKyBaoTri>> GetAllAsync()
        {
            return await _context.DangKyBaoTris
                .Include(x => x.GoiBaoTri)
                .Include(x => x.SanPham)
                .Include(x => x.DonHang)
                .ToListAsync();
        }

        public async Task<DangKyBaoTri> GetByIdAsync(int id)
        {
            return await _context.DangKyBaoTris
                .Include(x => x.GoiBaoTri)
                .Include(x => x.SanPham)
                .Include(x => x.DonHang)
                .FirstOrDefaultAsync(x => x.MaDK == id);
        }

        public async Task CreateAsync(DangKyBaoTri entity)
        {
            await _context.DangKyBaoTris.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DangKyBaoTri entity)
        {
            _context.DangKyBaoTris.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await GetByIdAsync(id);
            if (item != null)
            {
                _context.DangKyBaoTris.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
