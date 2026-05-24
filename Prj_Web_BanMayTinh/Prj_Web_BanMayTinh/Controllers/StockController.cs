using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prj_Web_BanMayTinh.ChucNangPhanQuyen;
using System.Data;

namespace Prj_Web_BanMayTinh.Controllers
{
   
        [Authorize(Roles = nameof(PhanQuyen.Admin))]
        public class StockController : Controller
        {
            private readonly IStockRepository _stockRepo;

            public StockController(IStockRepository stockRepo)
            {
                _stockRepo = stockRepo;
            }

            public async Task<IActionResult> Index(string sTerm = "")
            {
                var stocks = await _stockRepo.GetStocks(sTerm);
                return View(stocks);
            }

            public async Task<IActionResult> ManageStock(int sanPhamId)
            {
                var existingStock = await _stockRepo.GetStockBySanPhamId(sanPhamId);
                var stock = new StockDTO
                {
                    SanPhamId = sanPhamId,
                    Quantity = existingStock != null? existingStock.SoLuong : 0
                };
                return View(stock);
            }

            [HttpPost]
            public async Task<IActionResult> ManageStock(StockDTO stock)
            {
                if (!ModelState.IsValid)
                    return View(stock);
                try
                {
                    await _stockRepo.ManageStock(stock);
                    TempData["successMessage"] = "Stock is updated successfully.";
                }
                catch (Exception ex)
                {
                    TempData["errorMessage"] = "Something went wrong!!";
                }

                return RedirectToAction(nameof(Index));
            }
        }
    }

