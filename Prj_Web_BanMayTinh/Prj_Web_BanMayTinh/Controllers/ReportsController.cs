using Microsoft.AspNetCore.Mvc;

namespace Prj_Web_BanMayTinh.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IReportRepository _reportRepository;
        public ReportsController(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }
        // GET: ReportsController
        public async Task<ActionResult> TopFiveSellingSanPhams(DateTime? sDate = null, DateTime? eDate = null)
        {
            //try
            //{
                // by default, get last 7 days record
                DateTime startDate = sDate ?? DateTime.UtcNow.AddDays(-7);
                DateTime endDate = eDate ?? DateTime.UtcNow;
                var topFiveSellingSanPhams = await _reportRepository.GetTopNSellingSanPhamsByDate(startDate, endDate);
                var vm = new TopNSoldSanPhamsVm(startDate, endDate, topFiveSellingSanPhams);
                return View(vm);
            //}
            //catch (Exception ex)
            //{
            //    TempData["errorMessage"] = "Something went wrong";
            //    return RedirectToAction("Index", "Home");
            //}
        }
    }
}
