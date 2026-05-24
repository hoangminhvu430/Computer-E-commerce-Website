using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace Prj_Web_BanMayTinh.Repositories
{
    public class GioHangRepository : IGioHangRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GioHangRepository(ApplicationDbContext db,IHttpContextAccessor httpContextAccessor,
            UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }
        private string GetUserId()
        {
            var principal = _httpContextAccessor.HttpContext.User;
            string userId = _userManager.GetUserId(principal);
            return userId;
        }

        public async Task<int> AddItem(int sanphamId, int qty)
        {
            string userId = GetUserId();
            using var transaction = _db.Database.BeginTransaction();
            try
            {
                if (string.IsNullOrEmpty(userId))
                    throw new UnauthorizedAccessException("user is not logged-in");
                var cart = await GetCart(userId);
                if (cart is null)
                {
                    cart = new GioHang
                    {
                        MaNguoiDung = userId
                    };
                    _db.DbSetGioHang.Add(cart);
                }
                _db.SaveChanges();
                // cart detail section
                var cartItem = _db.DbSetChiTietGioHang
                                  .FirstOrDefault(a => a.MaGioHang == cart.MaGioHang && a.MaSanPham == sanphamId);
                if (cartItem is not null)
                {
                    cartItem.Soluong += qty;
                }
                else
                {
                    var sp = _db.DbSetSanPham.Find(sanphamId);
                    cartItem = new ChiTietGioHang
                    {
                        MaSanPham = sanphamId,
                        MaGioHang = cart.MaGioHang,
                        Soluong = qty,
                        DonGia = sp.Gia  // it is a new line after update
                    };
                    _db.DbSetChiTietGioHang.Add(cartItem);
                }
                _db.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
            }
            var cartItemCount = await GetCartItemCount(userId);
            return cartItemCount;
        }

        public async Task<int> RemoveItem(int saphamId)
        {
            //using var transaction = _db.Database.BeginTransaction();
            string userId = GetUserId();
            try
            {
                if (string.IsNullOrEmpty(userId))
                    throw new UnauthorizedAccessException("user is not logged-in");
                var cart = await GetCart(userId);
                if (cart is null)
                    throw new InvalidOperationException("Invalid cart");
                // cart detail section
                var cartItem = _db.DbSetChiTietGioHang
                                  .FirstOrDefault(a => a.MaGioHang == cart.MaGioHang && a.MaSanPham == saphamId);
                if (cartItem is null)
                    throw new InvalidOperationException("Not items in cart");
                else if (cartItem.Soluong == 1)
                    _db.DbSetChiTietGioHang.Remove(cartItem);
                else
                    cartItem.Soluong = cartItem.Soluong - 1;
                _db.SaveChanges();
            }
            catch (Exception ex)
            {

            }
            var cartItemCount = await GetCartItemCount(userId);
            return cartItemCount;
        }

        public async Task<GioHang> GetUserCart()
        {
            var userId = GetUserId();
            if (userId == null)
                throw new InvalidOperationException("Invalid userid");
            var shoppingCart = await _db.DbSetGioHang
                                  .Include(a => a.ChiTietGioHangs)
                                  .ThenInclude(a => a.SanPham)
                                  .ThenInclude(a => a.HangTon)
                                  .Include(a => a.ChiTietGioHangs)
                                  .ThenInclude(a => a.SanPham)
                                  .ThenInclude(a => a.ThuongHieu)
                                  .Where(a => a.MaNguoiDung == userId).FirstOrDefaultAsync();
            return shoppingCart;

        }

        public async Task<bool> DoCheckout(ThanhToanModel model)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // logic
                // move data from cartDetail to order and order detail then we will remove cart detail
                var userId = GetUserId();
                if (string.IsNullOrEmpty(userId))
                    throw new UnauthorizedAccessException("User is not logged-in");

                var cart = await GetCart(userId);
                if (cart is null)
                    throw new InvalidOperationException("Invalid cart");

                var cartDetail = _db.DbSetChiTietGioHang
                                    .Where(a => a.MaGioHang == cart.MaGioHang).ToList();
                if (cartDetail.Count == 0)
                    throw new InvalidOperationException("Cart is empty");
                var pendingRecord = _db.TrangThaiDonHang.FirstOrDefault(s => s.TenTrangThaiDonHang == "Chờ xác nhận");
                if (pendingRecord is null)
                    throw new InvalidOperationException("Trang thai don hang loi");
                var order = new DonHang
                {
                    MaNguoiDung = userId,
                    NgayTaoDonHang = DateTime.UtcNow,
                    Name = model.Name,
                    Email = model.Email,
                    MobileNumber = model.MobileNumber,
                    PaymentMethod = model.PaymentMethod,
                    Address = model.Address,
                    IsPaid = false,
                    MaTrangThaiDonHang = pendingRecord.MaTrangThaiDonHang
                };
                _db.DbSetDonHang.Add(order);
                await _db.SaveChangesAsync();

                foreach (var item in cartDetail)
                {
                    var orderDetail = new ChiTietDonHang
                    {
                        MaSanPham = item.MaSanPham,
                        MaDonHang = order.MaDonHang,
                        SoLuong = item.Soluong,
                        DonGia = item.DonGia,
                        DonHang = order
                    };
                    _db.DbSetChiTietDonHang.Add(orderDetail);

                    // update stock here

                    var stock = await _db.DbSetHangTon.FirstOrDefaultAsync(a => a.SanPhamId == item.MaSanPham);
                    if (stock == null)
                    {
                        throw new InvalidOperationException("Stock is null");
                    }

                    if (item.Soluong > stock.SoLuong)
                    {
                        throw new InvalidOperationException($"Only {stock.SoLuong} items(s) are available in the stock");
                    }
                    // decrease the number of quantity from the stock table
                    stock.SoLuong -= item.Soluong;
                }

                // removing the cartdetails
                _db.DbSetChiTietGioHang.RemoveRange(cartDetail);

                await _db.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch
            {

                throw;
            }
        }

        public async Task<GioHang> GetCart(string userId)
        {
            var cart = await _db.DbSetGioHang.FirstOrDefaultAsync(x => x.MaNguoiDung == userId);
            return cart;
        }

        public async Task<int> GetCartItemCount(string userId = "")
        {
            if (string.IsNullOrEmpty(userId)) // updated line
            {
                userId = GetUserId();
            }
            var data = await (from cart in _db.DbSetGioHang
                              join cartDetail in _db.DbSetChiTietGioHang
                              on cart.MaGioHang equals cartDetail.MaGioHang
                              where cart.MaNguoiDung == userId // updated line
                              select new { cartDetail.MaChiTietGioHang }
                        ).ToListAsync();
            return data.Count;
        }
    }
}
