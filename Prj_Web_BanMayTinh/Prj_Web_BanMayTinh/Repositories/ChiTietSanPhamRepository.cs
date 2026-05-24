using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public interface IChiTietSanPhamRepository
    {
        IEnumerable<ChiTietSanPham> GetAll();
        ChiTietSanPham? GetById(int id);
        IEnumerable<ChiTietSanPham> GetBySanPhamId(int maSanPham);
        void Add(ChiTietSanPham chiTiet);
        void Update(ChiTietSanPham chiTiet);
        void Delete(int id);
    }
    public class ChiTietSanPhamRepository : IChiTietSanPhamRepository
    {
        private readonly ApplicationDbContext _context;

        public ChiTietSanPhamRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả sản phẩm
        public IEnumerable<ChiTietSanPham> GetAll()
        {
            return _context.ChiTietSanPhams
                .Include(ct => ct.SanPham) 
                .ThenInclude(sp => sp.ThuongHieu)
                .ToList();
        }

        // Lấy chi tiết sản phẩm theo ID chi tiết
        public ChiTietSanPham? GetById(int id)
        {
            return _context.ChiTietSanPhams
                .Include(ct => ct.SanPham)
                .ThenInclude(sp => sp.ThuongHieu)
                .FirstOrDefault(ct => ct.Id == id);
        }

        // Lấy tất cả chi tiết của một sản phẩm (theo mã sản phẩm)
        public IEnumerable<ChiTietSanPham> GetBySanPhamId(int maSanPham)
        {
            return _context.ChiTietSanPhams
                .Where(ct => ct.MaSanPham == maSanPham)
                .Include(ct => ct.SanPham)
                .ThenInclude(sp => sp.ThuongHieu)
                .ToList();
        }

        // Thêm chi tiết sản phẩm mới
        public void Add(ChiTietSanPham chiTiet)
        {
            _context.ChiTietSanPhams.Add(chiTiet);
            _context.SaveChanges();
        }

        // Cập nhật chi tiết sản phẩm
        public void Update(ChiTietSanPham chiTiet)
        {
            _context.ChiTietSanPhams.Update(chiTiet);
            _context.SaveChanges();
        }

        // Xóa chi tiết sản phẩm
        public void Delete(int id)
        {
            var chiTiet = _context.ChiTietSanPhams.Find(id);
            if (chiTiet != null)
            {
                _context.ChiTietSanPhams.Remove(chiTiet);
                _context.SaveChanges();
            }
        }
    }
}
