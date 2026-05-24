using Microsoft.AspNetCore.Mvc;
using Prj_Web_BanMayTinh.Models;
using Prj_Web_BanMayTinh.Models.DTOs;
using System.Diagnostics;
using System.Drawing.Printing;
using X.PagedList.Extensions;

namespace Prj_Web_BanMayTinh.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHomeRepository _homeRepository;

        public HomeController(ILogger<HomeController> logger, IHomeRepository homeRepository)
        {
            _homeRepository = homeRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string sterm = "", int thuongHieuId = 0, int page = 1)
        {
            int pageSize = 8;
            IEnumerable<SanPham> sanPhams = await _homeRepository.GetSanPhams(sterm, thuongHieuId);
            IEnumerable<ThuongHieu> thuongHieus = await _homeRepository.ThuongHieus();
            var pagedSanPhams = sanPhams.ToPagedList(page, pageSize);
            SanPhamDisplayModel sanPhamModel = new SanPhamDisplayModel
            {
                SanPhams = pagedSanPhams,
                ThuongHieus = thuongHieus,
                STerm = sterm,
                ThuongHieuId = thuongHieuId
            };
            
            return View(sanPhamModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
