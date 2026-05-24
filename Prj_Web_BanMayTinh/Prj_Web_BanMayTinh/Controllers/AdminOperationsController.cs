using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Prj_Web_BanMayTinh.ChucNangPhanQuyen;
using Prj_Web_BanMayTinh.Constans;
using System.Data;

namespace Prj_Web_BanMayTinh.Controllers
{
    [Authorize(Roles = nameof(PhanQuyen.Admin))]
    public class AdminOperationsController : Controller
    {
        private readonly IUserOrderRepository _userOrderRepository;
        private readonly ApplicationDbContext _db; // THÊM ĐỂ LẤY DANH SÁCH TRẠNG THÁI

        public AdminOperationsController(
            IUserOrderRepository userOrderRepository,
            ApplicationDbContext db) // INJECT DbContext
        {
            _userOrderRepository = userOrderRepository;
            _db = db;
        }

        public async Task<IActionResult> AllOrders()
        {
            var orders = await _userOrderRepository.UserOrders(true);
            return View(orders);
        }

        public async Task<IActionResult> TogglePaymentStatus(int orderId)
        {
            try
            {
                await _userOrderRepository.TogglePaymentStatus(orderId);
            }
            catch (Exception ex)
            {
                // TODO: log ex
            }
            return RedirectToAction(nameof(AllOrders));
        }

        // GET: UpdateOrderStatus
        public async Task<IActionResult> UpdateOrderStatus(int orderId)
        {
            var order = await _userOrderRepository.GetOrderById(orderId);
            if (order == null)
            {
                return NotFound();
            }

            // LẤY DANH SÁCH TRẠNG THÁI TỪ DB
            var statusList = await _db.TrangThaiDonHang
                .Select(s => new SelectListItem
                {
                    Value = s.MaTrangThaiDonHang.ToString(),
                    Text = s.TenTrangThaiDonHang
                })
                .ToListAsync();

            var data = new UpdateOrderStatusModel
            {
                OrderId = orderId,
                OrderStatus = order.MaTrangThaiDonHang, // gán int
                OrderStatusList = statusList
            };

            return View(data);
        }

        // POST: UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(UpdateOrderStatusModel data)
        {
            if (!ModelState.IsValid)
            {
                // TẢI LẠI DANH SÁCH TRẠNG THÁI TỪ DB
                data.OrderStatusList = await _db.TrangThaiDonHang
                    .Select(s => new SelectListItem
                    {
                        Value = s.MaTrangThaiDonHang.ToString(),
                        Text = s.TenTrangThaiDonHang,
                        Selected = s.MaTrangThaiDonHang == data.OrderStatus
                    })
                    .ToListAsync();

                return View(data);
            }

            try
            {
                await _userOrderRepository.ChangeOrderStatus(data);
                TempData["msg"] = "Cập nhật trạng thái thành công!";
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Có lỗi xảy ra. Vui lòng thử lại.";
                // TODO: log ex
            }

            return RedirectToAction(nameof(UpdateOrderStatus), new { orderId = data.OrderId });
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
