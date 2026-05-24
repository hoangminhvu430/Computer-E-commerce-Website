using Microsoft.AspNetCore.Mvc;

namespace Prj_Web_BanMayTinh.Controllers
{
    public class GoiBaoTriController : Controller
    {
        private readonly IGoiBaoTriRepository _service;

        public GoiBaoTriController(IGoiBaoTriRepository service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string search)
        {
            var data = await _service.GetAllAsync();

            // Lọc theo tên hoặc mô tả nếu search không null hoặc rỗng
            if (!string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(g =>
                    g.TenGoi.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (g.MoTa != null && g.MoTa.Contains(search, StringComparison.OrdinalIgnoreCase))
                );
            }

            return View(data);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(GoiBaoTri model)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(model);
                return RedirectToAction("Index");
            }
            // Debug lỗi validation
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GoiBaoTri model)
        {
            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

    }
}
