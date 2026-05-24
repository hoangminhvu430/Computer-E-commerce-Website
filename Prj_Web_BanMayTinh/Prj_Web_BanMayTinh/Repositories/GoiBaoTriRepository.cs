using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public interface IGoiBaoTriRepository 
    {
        Task<IEnumerable<GoiBaoTri>> GetAllAsync();
        Task<GoiBaoTri> GetByIdAsync(int id);
        Task CreateAsync(GoiBaoTri entity);
        Task UpdateAsync(GoiBaoTri entity);
        Task DeleteAsync(int id);
    }
    public class GoiBaoTriRepository : IGoiBaoTriRepository
    {
        private readonly ApplicationDbContext _context;

        public GoiBaoTriRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GoiBaoTri>> GetAllAsync()
        {
            return await _context.GoiBaoTris.ToListAsync();
        }

        public async Task<GoiBaoTri> GetByIdAsync(int id)
        {
            return await _context.GoiBaoTris.FindAsync(id);
        }

        public async Task CreateAsync(GoiBaoTri entity)
        {
            await _context.GoiBaoTris.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(GoiBaoTri entity)
        {
            var existing = await _context.GoiBaoTris.FindAsync(entity.MaGoiBaoTri);
            if (existing != null)
            {
                existing.TenGoi = entity.TenGoi;
                existing.ThoiHanThang = entity.ThoiHanThang;
                existing.Gia = entity.Gia;
                existing.MoTa = entity.MoTa;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var item = await GetByIdAsync(id);
            if (item != null)
            {
                _context.GoiBaoTris.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
