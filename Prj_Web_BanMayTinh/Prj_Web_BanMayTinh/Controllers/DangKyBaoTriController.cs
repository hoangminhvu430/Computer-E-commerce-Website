using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Prj_Web_BanMayTinh.Controllers
{
    public class DangKyBaoTriController : Controller
    {
        private readonly IDangKyBaoTriRepository _dkRepo;
        private readonly IGoiBaoTriRepository _goiRepo;
        private readonly IUserOrderRepository _donHangRepo;
        private readonly ISanPhamRepository _sanPhamRepo;
        private readonly ILichSuBaoTriRepository _lichSuRepo; // THÊM
        private readonly UserManager<IdentityUser> _userManager;

        public DangKyBaoTriController(
            IDangKyBaoTriRepository dkRepo,
            IGoiBaoTriRepository goiRepo,
            IUserOrderRepository donHangRepo,
            ISanPhamRepository sanPhamRepo,
            ILichSuBaoTriRepository lichSuRepo, // THÊM
            UserManager<IdentityUser> userManager)
        {
            _dkRepo = dkRepo;
            _goiRepo = goiRepo;
            _donHangRepo = donHangRepo;
            _sanPhamRepo = sanPhamRepo;
            _lichSuRepo = lichSuRepo; // THÊM
            _userManager = userManager;
        }

        // --------------------------------------------------------------------
        // ADMIN xem tất cả – khách hàng chỉ xem cái của mình
        // --------------------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var all = await _dkRepo.GetAllAsync();

            // Nếu là admin → trả toàn bộ
            if (User.IsInRole("Admin"))
                return View(all);

            // Nếu là người dùng → chỉ xem cái của mình
            var data = all.Where(x => x.DonHang.MaNguoiDung == userId);
            return View(data);
        }

        // --------------------------------------------------------------------
        // FORM TẠO
        // --------------------------------------------------------------------
        public async Task<IActionResult> Create(int? maDonHang)
        {
            var userId = _userManager.GetUserId(User);

            // dropdown đơn hàng chỉ của User
            ViewBag.DonHangList = new SelectList(
                await _donHangRepo.GetDonHangByUser(userId),
                "MaDonHang", "MaDonHang", maDonHang
            );

            // dropdown sản phẩm theo đơn hàng
            if (maDonHang == null)
                ViewBag.SanPhamList = new SelectList(new List<SanPham>(), "MaSanPham", "TenSanPham");
            else
                ViewBag.SanPhamList = new SelectList(
                    await _sanPhamRepo.GetSanPhamTheoDonHang(maDonHang.Value),
                    "MaSanPham", "TenSanPham"
                );

            // gói bảo trì
            var goiBaoTriList = await _goiRepo.GetAllAsync();
            ViewBag.GoiBaoTriList = new SelectList(goiBaoTriList, "MaGoiBaoTri", "TenGoi");
            ViewBag.GoiBaoTriData = goiBaoTriList; // Để hiển thị giá

            return View();
        }

        // --------------------------------------------------------------------
        // POST CREATE - TỰ ĐỘNG TẠO LỊCH SỬ BẢO TRÌ
        // --------------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DangKyBaoTri model)
        {
            // xoá lỗi navigation
            ModelState.Remove("DonHang");
            ModelState.Remove("SanPham");
            ModelState.Remove("GoiBaoTri");
            ModelState.Remove("LichSuBaoTris");

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Tạo đăng ký bảo trì
                    await _dkRepo.CreateAsync(model);

                    // 2. Lấy thông tin gói bảo trì để lấy giá
                    var goiBaoTri = await _goiRepo.GetByIdAsync(model.MaGoiBaoTri);
                    var sanPham = await _sanPhamRepo.GetSanPhamById(model.MaSanPham);

                    // 3. Tự động tạo lịch sử bảo trì đầu tiên
                    var lichSu = new LichSuBaoTri
                    {
                        MaDK = model.MaDK,
                        NgayBaoTri = DateTime.Now,
                        NoiDung = goiBaoTri?.MoTa ?? $"Đăng ký gói bảo trì {goiBaoTri?.TenGoi}",
                        ChiPhi = goiBaoTri?.Gia ?? 0
                    };

                    await _lichSuRepo.CreateAsync(lichSu);

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
                }
            }

            // load lại dropdown khi lỗi
            var userId = _userManager.GetUserId(User);

            ViewBag.DonHangList = new SelectList(
                await _donHangRepo.GetDonHangByUser(userId),
                "MaDonHang", "MaDonHang", model.MaDonHang
            );

            ViewBag.SanPhamList = model.MaDonHang > 0
                ? new SelectList(await _sanPhamRepo.GetSanPhamTheoDonHang(model.MaDonHang),
                    "MaSanPham", "TenSanPham", model.MaSanPham)
                : new SelectList(new List<SanPham>(), "MaSanPham", "TenSanPham");

            var goiBaoTriList = await _goiRepo.GetAllAsync();
            ViewBag.GoiBaoTriList = new SelectList(goiBaoTriList, "MaGoiBaoTri", "TenGoi", model.MaGoiBaoTri);
            ViewBag.GoiBaoTriData = goiBaoTriList;

            return View(model);
        }

        // --------------------------------------------------------------------
        // EDIT
        // --------------------------------------------------------------------
        public async Task<IActionResult> Edit(int id, int? maDonHang)
        {
            var item = await _dkRepo.GetByIdAsync(id);
            if (item == null) return NotFound();

            int selectedDonHang = maDonHang ?? item.MaDonHang;

            ViewBag.DonHangList = new SelectList(
                await _donHangRepo.GetDonHangs(),
                "MaDonHang", "MaDonHang", selectedDonHang
            );

            ViewBag.SanPhamList = new SelectList(
                await _sanPhamRepo.GetSanPhamTheoDonHang(selectedDonHang),
                "MaSanPham", "TenSanPham", item.MaSanPham
            );

            ViewBag.GoiBaoTriList = new SelectList(
                await _goiRepo.GetAllAsync(),
                "MaGoiBaoTri", "TenGoi", item.MaGoiBaoTri
            );

            return View(item);
        }

        // --------------------------------------------------------------------
        // POST EDIT
        // --------------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DangKyBaoTri model)
        {
            ModelState.Remove("DonHang");
            ModelState.Remove("SanPham");
            ModelState.Remove("GoiBaoTri");
            ModelState.Remove("LichSuBaoTris");

            if (ModelState.IsValid)
            {
                await _dkRepo.UpdateAsync(model);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DonHangList = new SelectList(await _donHangRepo.GetDonHangs(),
                "MaDonHang", "MaDonHang", model.MaDonHang);

            ViewBag.SanPhamList = model.MaDonHang > 0
                ? new SelectList(await _sanPhamRepo.GetSanPhamTheoDonHang(model.MaDonHang),
                    "MaSanPham", "TenSanPham", model.MaSanPham)
                : new SelectList(new List<SanPham>(), "MaSanPham", "TenSanPham");

            ViewBag.GoiBaoTriList = new SelectList(await _goiRepo.GetAllAsync(),
                "MaGoiBaoTri", "TenGoi", model.MaGoiBaoTri);

            return View(model);
        }

        // --------------------------------------------------------------------
        // DELETE
        // --------------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _dkRepo.DeleteAsync(id);
            }
            catch
            {
                TempData["ErrorMessage"] = "Không thể xóa vì có lịch sử bảo trì liên quan!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}