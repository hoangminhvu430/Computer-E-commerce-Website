using Microsoft.AspNetCore.Mvc;

namespace Prj_Web_BanMayTinh.Controllers
{
    public class LichSuBaoTriController : Controller
    {
        private readonly ILichSuBaoTriRepository _service;

        public LichSuBaoTriController(ILichSuBaoTriRepository service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var ds = await _service.GetAllAsync();
            return View(ds);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Xóa lịch sử bảo trì thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy lịch sử bảo trì!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
