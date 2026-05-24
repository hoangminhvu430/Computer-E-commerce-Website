using Humanizer.Localisation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prj_Web_BanMayTinh.ChucNangPhanQuyen;
using System.Data;

namespace Prj_Web_BanMayTinh.Controllers
{
    [Authorize(Roles = nameof(PhanQuyen.Admin))]
    public class ThuongHieuController : Controller
    {
        private readonly IThuongHieuRepository _thRepo;
        public ThuongHieuController(IThuongHieuRepository thRepo)
        {
            _thRepo = thRepo;
        }
        public async Task<IActionResult> Index()
        {
            var th = await _thRepo.GetThuongHieus();
            return View(th);
        }

        public IActionResult AddThuongHieu()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddThuongHieu(ThuongHieuDTO thDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(thDTO);
            }
            try
            {
                var genreToAdd = new ThuongHieu { TenThuongHieu = thDTO.TenThuongHieu, MaThuongHieu = thDTO.Id };
                await _thRepo.AddThuongHieu(genreToAdd);
                TempData["successMessage"] = "Genre added successfully";
                return RedirectToAction(nameof(AddThuongHieu));
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Genre could not added!";
                return View(thDTO);
            }

        }

        public async Task<IActionResult> UpdateThuongHieu(int id)
        {
            var genre = await _thRepo.GetThuongHieuById(id);
            if (genre is null)
                throw new InvalidOperationException($"Genre with id: {id} does not found");
            var genreToUpdate = new ThuongHieuDTO
            {
                Id = genre.MaThuongHieu,
                TenThuongHieu = genre.TenThuongHieu
            };
            return View(genreToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateThuongHieu(ThuongHieuDTO thDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(thDTO);
            }
            try
            {
                var genre = new ThuongHieu { TenThuongHieu = thDTO.TenThuongHieu, MaThuongHieu = thDTO.Id };
                await _thRepo.UpdateThuongHieu(genre);
                TempData["successMessage"] = "Genre is updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Genre could not updated!";
                return View(thDTO);
            }

        }

        public async Task<IActionResult> DeleteThuongHieu(int id)
        {
            var genre = await _thRepo.GetThuongHieuById(id);
            if (genre is null)
                throw new InvalidOperationException($"Genre with id: {id} does not found");
            await _thRepo.DeleteThuongHieu(genre);
            return RedirectToAction(nameof(Index));

        }
    }
}
