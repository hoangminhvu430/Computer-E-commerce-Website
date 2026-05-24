using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _context;

        public StockRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<HangTon?> GetStockBySanPhamId(int sanPhamId) => await _context.DbSetHangTon.FirstOrDefaultAsync(s => s.SanPhamId == sanPhamId);

        public async Task ManageStock(StockDTO stockToManage)
        {
            Console.WriteLine($"[DEBUG] Request: SanPhamId={stockToManage.SanPhamId}, Quantity={stockToManage.Quantity}");

            var existingStock = await _context.DbSetHangTon
                .FirstOrDefaultAsync(s => s.SanPhamId == stockToManage.SanPhamId);

            if (existingStock == null)
            {
                Console.WriteLine("[DEBUG] Không tìm thấy hàng tồn — EF sẽ Add mới");
                Console.WriteLine($"[DEBUG] Kiểm tra SanPham tồn tại trong DB chưa?");

                var sp = await _context.DbSetSanPham.FindAsync(stockToManage.SanPhamId);
                Console.WriteLine(sp == null
                    ? "[DEBUG] ❌ SanPham KHÔNG tồn tại => chắc chắn lỗi FK"
                    : "[DEBUG] ✅ SanPham có tồn tại, MaSanPham=" + sp.MaSanPham);

                var stock = new HangTon
                {
                    SanPhamId = stockToManage.SanPhamId,
                    SoLuong = stockToManage.Quantity
                };
                _context.DbSetHangTon.Add(stock);
            }
            else
            {
                Console.WriteLine($"[DEBUG] Cập nhật hàng tồn cũ, HangTonId={existingStock.HangTonId}");
                existingStock.SoLuong = stockToManage.Quantity;
                _context.DbSetHangTon.Update(existingStock);
            }

            var result = await _context.SaveChangesAsync();
            Console.WriteLine($"[DEBUG] SaveChangesAsync() result = {result}");
        }



        public async Task<IEnumerable<StockDisplayModel>> GetStocks(string sTerm = "")
        {
            var stocksQuery = _context.DbSetSanPham
                                        .AsNoTracking()
                                      .Include(b => b.HangTon)
                                      .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(sTerm))
            {
                stocksQuery = stocksQuery.Where(b => b.TenSanPham.StartsWith(sTerm.ToLower()));
            }

            var stocks = stocksQuery
                .AsNoTracking()
                .Select(sp => new StockDisplayModel
                {
                    SanPhamId = sp.MaSanPham,
                    TenSanPham = sp.TenSanPham,
                    Quantity = sp.SoLuong == null ? 0 : sp.HangTon.SoLuong
                });
            return stocks;
        }

    }

    public interface IStockRepository
    {
        Task<IEnumerable<StockDisplayModel>> GetStocks(string sTerm = "");
        Task<HangTon?> GetStockBySanPhamId(int sanPhamId);
        Task ManageStock(StockDTO stockToManage);
    }
}

