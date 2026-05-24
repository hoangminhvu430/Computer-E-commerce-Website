using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Repositories
{
    public class UserOrderRepository : IUserOrderRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<IdentityUser> _userManager;


        public UserOrderRepository(ApplicationDbContext db,
            UserManager<IdentityUser> userManager,
             IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        public async Task ChangeOrderStatus(UpdateOrderStatusModel data)
        {
            var order = await _db.DbSetDonHang.FindAsync(data.OrderId);
            if (order == null)
            {
                throw new InvalidOperationException($"order withi id:{data.OrderId} does not found");
            }
            order.MaTrangThaiDonHang = data.OrderStatus;
            await _db.SaveChangesAsync();
        }

        public async Task<DonHang?> GetOrderById(int id)
        {
            return await _db.DbSetDonHang.FindAsync(id);
        }

        public async Task TogglePaymentStatus(int orderId)
        {
            var order = await _db.DbSetDonHang.FindAsync(orderId);
            if (order == null)
            {
                throw new InvalidOperationException($"order withi id:{orderId} does not found");
            }
            order.IsPaid = !order.IsPaid;
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<DonHang>> UserOrders(bool getAll = false)
        {
            var orders = _db.DbSetDonHang
                           .Include(x => x.ChiTietDonHangs)
                           .ThenInclude(x => x.SanPham)
                           .ThenInclude(x => x.ThuongHieu)
                           .Include(x => x.TrangThaiDonHang).AsQueryable();
            if (!getAll)
            {
                var userId = GetUserId();
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("User is not logged-in");
                orders = orders.Where(a => a.MaNguoiDung == userId);
                //                return await orders.ToListAsync();
            }

            return await orders.ToListAsync();
        }

        private string GetUserId()
        {
            var principal = _httpContextAccessor.HttpContext.User;
            string userId = _userManager.GetUserId(principal);
            return userId;
        }

        public async Task<IEnumerable<DonHang>> GetDonHangs()
        {
            return await _db.DbSetDonHang
                .Include(x => x.ChiTietDonHangs)
                .ThenInclude(x => x.SanPham)
                .ToListAsync();
        }

        public async Task<IEnumerable<DonHang>> GetDonHangByUser(string userId)
        {
            return await _db.DbSetDonHang
                .Where(x => x.MaNguoiDung == userId)
                .Include(x => x.ChiTietDonHangs)
                .ToListAsync();
        }

    }
}
