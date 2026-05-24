using Humanizer.Localisation;
using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public interface IThuongHieuRepository
    {
        Task AddThuongHieu(ThuongHieu th);
        Task UpdateThuongHieu(ThuongHieu th);
        Task DeleteThuongHieu(ThuongHieu th);
        Task<ThuongHieu?> GetThuongHieuById(int id);
        Task<IEnumerable<ThuongHieu>> GetThuongHieus();
    }
    public class ThuongHieuRepository : IThuongHieuRepository
    {
        private readonly ApplicationDbContext _context;
        public ThuongHieuRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddThuongHieu(ThuongHieu th)
        {
            _context.DbSetThuongHieu.Add(th);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateThuongHieu(ThuongHieu th)
        {
            _context.DbSetThuongHieu.Update(th);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteThuongHieu(ThuongHieu th)
        {
            _context.DbSetThuongHieu.Remove(th);
            await _context.SaveChangesAsync();
        }

        public async Task<ThuongHieu?> GetThuongHieuById(int id)
        {
            return await _context.DbSetThuongHieu.FindAsync(id);
        }

        public async Task<IEnumerable<ThuongHieu>> GetThuongHieus()
        {
            return await _context.DbSetThuongHieu.ToListAsync();
        }
    }
}
