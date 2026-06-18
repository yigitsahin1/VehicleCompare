using Microsoft.AspNetCore.Mvc;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.ENTITIES.Models;
using VehicleCompare.MVCUI.Areas.Admin.Models.Brand;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : AdminBaseController
    {
        private readonly IBrandManager _brandManager;

        public BrandController(IBrandManager brandManager)
        {
            _brandManager = brandManager;
        }

        public async Task<IActionResult> Index()
        {
            List<Brand> brands = await _brandManager.GetAllAsync();

            brands = brands
                .OrderBy(x => x.Name)
                .ToList();

            return View(brands);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BrandCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                Brand brand = new Brand
                {
                    Name = model.Name,
                    LogoUrl = model.LogoUrl
                };

                await _brandManager.AddAsync(brand);

                TempData["SuccessMessage"] = "Marka başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Brand? brand = await _brandManager.GetByIdAsync(id);

            if (brand == null)
            {
                TempData["ErrorMessage"] = "Marka bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            BrandEditVm model = new BrandEditVm
            {
                Id = brand.Id,
                Name = brand.Name,
                LogoUrl = brand.LogoUrl
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BrandEditVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                Brand? brand = await _brandManager.GetByIdAsync(model.Id);

                if (brand == null)
                {
                    TempData["ErrorMessage"] = "Marka bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                brand.Name = model.Name;
                brand.LogoUrl = model.LogoUrl;

                await _brandManager.UpdateAsync(brand);

                TempData["SuccessMessage"] = "Marka başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Brand? brand = await _brandManager.GetByIdAsync(id);

            if (brand == null)
            {
                TempData["ErrorMessage"] = "Marka bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            await _brandManager.DeleteAsync(brand);

            TempData["SuccessMessage"] = "Marka başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}