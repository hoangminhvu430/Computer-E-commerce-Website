using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Prj_Web_BanMayTinh.ChucNangPhanQuyen;
using Prj_Web_BanMayTinh.Shared;
using System.Data;

namespace Prj_Web_BanMayTinh.Controllers
{
    [Authorize(Roles = nameof(PhanQuyen.Admin))]
    public class SanPhamController : Controller
    {
        private readonly ISanPhamRepository _spRepo;
        private readonly IThuongHieuRepository _thRepo;
        private readonly IFileService _fileService;

        public SanPhamController(ISanPhamRepository spRepo, IThuongHieuRepository thRepo, IFileService fileService)
        {
            _spRepo = spRepo;
            _thRepo = thRepo;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index()
        {
            var sanPhams = await _spRepo.GetSanPhams();
            return View(sanPhams);
        }

        public async Task<IActionResult> AddSanPham()
        {
            var genreSelectList = (await _thRepo.GetThuongHieus()).Select(genre => new SelectListItem
            {
                Text = genre.TenThuongHieu,
                Value = genre.MaThuongHieu.ToString(),
            });
            SanPhamDTO sanPhamToAdd = new() { ThuongHieuList = genreSelectList };
            return View(sanPhamToAdd);
        }

        [HttpPost]
        public async Task<IActionResult> AddSanPham(SanPhamDTO sanPhamToAdd)
        {
            var genreSelectList = (await _thRepo.GetThuongHieus()).Select(genre => new SelectListItem
            {
                Text = genre.TenThuongHieu,
                Value = genre.MaThuongHieu.ToString(),
            });
            sanPhamToAdd.ThuongHieuList = genreSelectList;

            if (!ModelState.IsValid)
                return View(sanPhamToAdd);

            try
            {
                if (sanPhamToAdd.ImageFile != null)
                {
                    if (sanPhamToAdd.ImageFile.Length > 1 * 1024 * 1024)
                    {
                        throw new InvalidOperationException("Image file can not exceed 1 MB");
                    }
                    string[] allowedExtensions = new[] { ".jpeg", ".jpg", ".png" };
                    string imageName = await _fileService.SaveFile(sanPhamToAdd.ImageFile, allowedExtensions);
                    sanPhamToAdd.Image = imageName;
                }
                // manual mapping of BookDTO -> Book
                SanPham sp = new()
                {
                    MaSanPham = sanPhamToAdd.Id,
                    TenSanPham = sanPhamToAdd.TenSanPham,
                    MoTa = sanPhamToAdd.Mota,
                    HinhAnh = sanPhamToAdd.Image,
                    MaThuongHieu = sanPhamToAdd.ThuongHieuId,
                    Gia = sanPhamToAdd.Price
                };
                await _spRepo.AddSanPham(sp);
                TempData["successMessage"] = "San pham is added successfully";
                return RedirectToAction(nameof(AddSanPham));
            }
            catch (InvalidOperationException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(sanPhamToAdd);
            }
            catch (FileNotFoundException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(sanPhamToAdd);
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Error on saving data";
                return View(sanPhamToAdd);
            }
        }

        public async Task<IActionResult> UpdateSanPham(int id)
        {
            var book = await _spRepo.GetSanPhamById(id);
            if (book == null)
            {
                TempData["errorMessage"] = $"Book with the id: {id} does not found";
                return RedirectToAction(nameof(Index));
            }
            var genreSelectList = (await _thRepo.GetThuongHieus()).Select(genre => new SelectListItem
            {
                Text = genre.TenThuongHieu,
                Value = genre.MaThuongHieu.ToString(),
                Selected = genre.MaThuongHieu == book.MaThuongHieu
            });
            SanPhamDTO bookToUpdate = new()
            {
                ThuongHieuList = genreSelectList,
                TenSanPham = book.TenSanPham,
                Mota = book.MoTa,
                ThuongHieuId = book.MaThuongHieu,
                Price = book.Gia,
                Image = book.HinhAnh
            };
            return View(bookToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSanPham(SanPhamDTO bookToUpdate)
        {
            var genreSelectList = (await _thRepo.GetThuongHieus()).Select(genre => new SelectListItem
            {
                Text = genre.TenThuongHieu,
                Value = genre.MaThuongHieu.ToString(),
                Selected = genre.MaThuongHieu == bookToUpdate.ThuongHieuId
            });
            bookToUpdate.ThuongHieuList = genreSelectList;

            if (!ModelState.IsValid)
                return View(bookToUpdate);

            try
            {
                string oldImage = "";
                if (bookToUpdate.ImageFile != null)
                {
                    if (bookToUpdate.ImageFile.Length > 1 * 1024 * 1024)
                    {
                        throw new InvalidOperationException("Image file can not exceed 1 MB");
                    }
                    string[] allowedExtensions = new[] { ".jpeg", ".jpg", ".png" };
                    string imageName = await _fileService.SaveFile(bookToUpdate.ImageFile, allowedExtensions);
                    // hold the old image name. Because we will delete this image after updating the new
                    oldImage = bookToUpdate.Image;
                    bookToUpdate.Image = imageName;
                }
                // manual mapping of BookDTO -> Book
                SanPham book = new()
                {
                    MaSanPham = bookToUpdate.Id,
                    TenSanPham = bookToUpdate.TenSanPham,
                    MoTa = bookToUpdate.Mota,
                    MaThuongHieu = bookToUpdate.ThuongHieuId,
                    Gia = bookToUpdate.Price,
                    HinhAnh = bookToUpdate.Image
                };
                await _spRepo.UpdateSanPham(book);
                // if image is updated, then delete it from the folder too
                if (!string.IsNullOrWhiteSpace(oldImage))
                {
                    _fileService.DeleteFile(oldImage);
                }
                TempData["successMessage"] = "Book is updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(bookToUpdate);
            }
            catch (FileNotFoundException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(bookToUpdate);
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Error on saving data";
                return View(bookToUpdate);
            }
        }

        public async Task<IActionResult> DeleteSanPham(int id)
        {
            try
            {
                var book = await _spRepo.GetSanPhamById(id);
                if (book == null)
                {
                    TempData["errorMessage"] = $"Book with the id: {id} does not found";
                }
                else
                {
                    await _spRepo.DeleteSanPham(book);
                    if (!string.IsNullOrWhiteSpace(book.HinhAnh))
                    {
                        _fileService.DeleteFile(book.HinhAnh);
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["errorMessage"] = ex.Message;
            }
            catch (FileNotFoundException ex)
            {
                TempData["errorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Error on deleting the data";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
