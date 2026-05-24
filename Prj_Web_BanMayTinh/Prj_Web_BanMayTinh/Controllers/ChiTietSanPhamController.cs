using Microsoft.AspNetCore.Mvc;

namespace Prj_Web_BanMayTinh.Controllers
{
    public class ChiTietSanPhamController : Controller
    {
        private readonly IChiTietSanPhamRepository _repository;
        private readonly IHomeRepository _homeRepo;

        public ChiTietSanPhamController(IChiTietSanPhamRepository repository, IHomeRepository homeRepo)
        {
            _repository = repository;
            _homeRepo = homeRepo;
        }

        // GET: /ChiTietSanPham/
        public IActionResult Index()
        {
            var chiTiet = _repository.GetAll();
            return View(chiTiet);
        }

        // GET: /ChiTietSanPham/Details/5
        public IActionResult Details(int id)
        {
            // id ở đây chính là MaSanPham
            var chiTiet = _repository.GetBySanPhamId(id).FirstOrDefault();
            if (chiTiet == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(chiTiet);
        }

        public async Task<IActionResult> Add()
        {
            var sanPhams = await _homeRepo.GetSanPhams("", 0);
            ViewBag.SanPhams = sanPhams;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ChiTietSanPham model)
        {
            // Bỏ qua lỗi cho navigation property
            ModelState.Remove("SanPham");

            if (!ModelState.IsValid)
            {
                var sanPhams = await _homeRepo.GetSanPhams("", 0);
                ViewBag.SanPhams = sanPhams;
                TempData["ErrorMessage"] = "Dữ liệu nhập không hợp lệ!";
                return View(model);
            }

            // Kiểm tra xem sản phẩm này đã có chi tiết chưa
            var existing = _repository.GetBySanPhamId(model.MaSanPham).FirstOrDefault();
            if (existing != null)
            {
                TempData["ErrorMessage"] = "Sản phẩm này đã có chi tiết, không thể thêm trùng!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _repository.Add(model);
                TempData["SuccessMessage"] = "Thêm chi tiết sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm chi tiết sản phẩm: " + ex.Message;
                var sanPhams = await _homeRepo.GetSanPhams("", 0);
                ViewBag.SanPhams = sanPhams;
                return View(model);
            }
        }

        // GET: /ChiTietSanPham/Edit/5
        public IActionResult Edit(int id)
        {
            var chiTiet = _repository.GetById(id);
            if (chiTiet == null)
            {
                return NotFound();
            }
            return View(chiTiet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ChiTietSanPham chiTiet)
        {
            // Bỏ qua lỗi validation cho navigation property
            ModelState.Remove("SanPham");
            if (id != chiTiet.Id)
            {
                TempData["ErrorMessage"] = "Dữ liệu không hợp lệ!";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Dữ liệu nhập không hợp lệ!";
                return View(chiTiet);
            }

            var existing = _repository.GetById(id);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy chi tiết sản phẩm cần cập nhật!";
                return RedirectToAction(nameof(Index));
            }

            // Cập nhật thủ công các trường
            existing.CPU = chiTiet.CPU;
            existing.RAM = chiTiet.RAM;
            existing.OCung = chiTiet.OCung;
            existing.CardDoHoa = chiTiet.CardDoHoa;
            existing.HeDieuHanh = chiTiet.HeDieuHanh;
            existing.Pin = chiTiet.Pin;
            existing.MoTaThem = chiTiet.MoTaThem;

            _repository.Update(existing);

            TempData["SuccessMessage"] = "Cập nhật chi tiết sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }


        // GET: /ChiTietSanPham/Delete/5
        public IActionResult Delete(int id)
        {
            var chiTiet = _repository.GetById(id);
            if (chiTiet == null)
            {
                return NotFound();
            }
            return View(chiTiet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var chiTiet = _repository.GetById(id);
            if (chiTiet == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy chi tiết sản phẩm!";
                return RedirectToAction(nameof(Index));
            }

            _repository.Delete(id);
            TempData["SuccessMessage"] = "Đã xóa chi tiết sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

    }
}
