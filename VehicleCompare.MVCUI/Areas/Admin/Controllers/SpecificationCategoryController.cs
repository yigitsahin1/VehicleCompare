using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.MVCUI.Areas.Admin.Models.SpecificationCategory;
using SpecificationCategoryEntity =
    VehicleCompare.ENTITIES.Models.SpecificationCategory;
using VehicleTypeEntity =
    VehicleCompare.ENTITIES.Models.VehicleType;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SpecificationCategoryController : AdminBaseController
    {
        private readonly ISpecificationCategoryManager _specificationCategoryManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;

        public SpecificationCategoryController(
            ISpecificationCategoryManager specificationCategoryManager,
            IVehicleTypeManager vehicleTypeManager)
        {
            _specificationCategoryManager = specificationCategoryManager;
            _vehicleTypeManager = vehicleTypeManager;
        }

        public async Task<IActionResult> Index()
        {
            List<SpecificationCategoryEntity> categories =
                await _specificationCategoryManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            List<SpecificationCategoryListVm> model = categories
                .Select(category => new SpecificationCategoryListVm
                {
                    Id = category.Id,
                    VehicleTypeName = vehicleTypes
                        .FirstOrDefault(x => x.Id == category.VehicleTypeId)?
                        .Name ?? "-",
                    Name = category.Name,
                    DisplayOrder = category.DisplayOrder,
                    Status = category.Status.ToString(),
                    CreatedDate = category.CreatedDate
                })
                .OrderBy(x => x.VehicleTypeName)
                .ThenBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadVehicleTypeSelectListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            SpecificationCategoryCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadVehicleTypeSelectListAsync(model.VehicleTypeId);

                return View(model);
            }

            try
            {
                SpecificationCategoryEntity category =
                    new SpecificationCategoryEntity
                    {
                        VehicleTypeId = model.VehicleTypeId,
                        Name = model.Name,
                        DisplayOrder = model.DisplayOrder
                    };

                await _specificationCategoryManager.AddAsync(category);

                TempData["SuccessMessage"] =
                    "Özellik kategorisi başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadVehicleTypeSelectListAsync(model.VehicleTypeId);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            SpecificationCategoryEntity? category =
                await _specificationCategoryManager.GetByIdAsync(id);

            if (category == null)
            {
                TempData["ErrorMessage"] =
                    "Özellik kategorisi bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            SpecificationCategoryEditVm model =
                new SpecificationCategoryEditVm
                {
                    Id = category.Id,
                    VehicleTypeId = category.VehicleTypeId,
                    Name = category.Name,
                    DisplayOrder = category.DisplayOrder
                };

            await LoadVehicleTypeSelectListAsync(model.VehicleTypeId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            SpecificationCategoryEditVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadVehicleTypeSelectListAsync(model.VehicleTypeId);

                return View(model);
            }

            try
            {
                SpecificationCategoryEntity? category =
                    await _specificationCategoryManager.GetByIdAsync(model.Id);

                if (category == null)
                {
                    TempData["ErrorMessage"] =
                        "Özellik kategorisi bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                category.VehicleTypeId = model.VehicleTypeId;
                category.Name = model.Name;
                category.DisplayOrder = model.DisplayOrder;

                await _specificationCategoryManager.UpdateAsync(category);

                TempData["SuccessMessage"] =
                    "Özellik kategorisi başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadVehicleTypeSelectListAsync(model.VehicleTypeId);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            SpecificationCategoryEntity? category =
                await _specificationCategoryManager.GetByIdAsync(id);

            if (category == null)
            {
                TempData["ErrorMessage"] =
                    "Özellik kategorisi bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            await _specificationCategoryManager.DeleteAsync(category);

            TempData["SuccessMessage"] =
                "Özellik kategorisi başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadVehicleTypeSelectListAsync(
            int selectedVehicleTypeId = 0)
        {
            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            ViewBag.VehicleTypes = new SelectList(
                vehicleTypes.OrderBy(x => x.Name),
                "Id",
                "Name",
                selectedVehicleTypeId);
        }
    }
}