using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.MVCUI.Areas.Admin.Models.VehicleVersion;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VehicleVersionController : AdminBaseController
    {
        private readonly IVehicleVersionManager _vehicleVersionManager;
        private readonly IVehicleModelManager _vehicleModelManager;
        private readonly IBrandManager _brandManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;

        public VehicleVersionController(
            IVehicleVersionManager vehicleVersionManager,
            IVehicleModelManager vehicleModelManager,
            IBrandManager brandManager,
            IVehicleTypeManager vehicleTypeManager)
        {
            _vehicleVersionManager = vehicleVersionManager;
            _vehicleModelManager = vehicleModelManager;
            _brandManager = brandManager;
            _vehicleTypeManager = vehicleTypeManager;
        }

        public async Task<IActionResult> Index()
        {
            var vehicleVersions =
                await _vehicleVersionManager.GetAllAsync();

            var vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            var brands =
                await _brandManager.GetAllAsync();

            var vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            var model = vehicleVersions
                .Select(vehicleVersion =>
                {
                    var vehicleModel = vehicleModels
                        .FirstOrDefault(x => x.Id == vehicleVersion.VehicleModelId);

                    var brand = vehicleModel == null
                        ? null
                        : brands.FirstOrDefault(x => x.Id == vehicleModel.BrandId);

                    var vehicleType = vehicleModel == null
                        ? null
                        : vehicleTypes.FirstOrDefault(x => x.Id == vehicleModel.VehicleTypeId);

                    return new VehicleVersionListVm
                    {
                        Id = vehicleVersion.Id,
                        BrandName = brand?.Name ?? "-",
                        VehicleTypeName = vehicleType?.Name ?? "-",
                        VehicleModelName = vehicleModel?.Name ?? "-",
                        ModelYear = vehicleVersion.ModelYear,
                        Name = vehicleVersion.Name,
                        ImageUrl = vehicleVersion.ImageUrl,
                        Status = vehicleVersion.Status.ToString(),
                        CreatedDate = vehicleVersion.CreatedDate
                    };
                })
                .OrderBy(x => x.BrandName)
                .ThenBy(x => x.VehicleModelName)
                .ThenByDescending(x => x.ModelYear)
                .ThenBy(x => x.Name)
                .ToList();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadVehicleModelSelectListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleVersionCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadVehicleModelSelectListAsync(model.VehicleModelId);

                return View(model);
            }

            try
            {
                var vehicleVersion =
                    new VehicleCompare.ENTITIES.Models.VehicleVersion
                    {
                        VehicleModelId = model.VehicleModelId,
                        ModelYear = model.ModelYear,
                        Name = model.Name,
                        ImageUrl = model.ImageUrl
                    };

                await _vehicleVersionManager.AddAsync(vehicleVersion);

                TempData["SuccessMessage"] =
                    "Araç versiyonu başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadVehicleModelSelectListAsync(model.VehicleModelId);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vehicleVersion =
                await _vehicleVersionManager.GetByIdAsync(id);

            if (vehicleVersion == null)
            {
                TempData["ErrorMessage"] = "Araç versiyonu bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            var model = new VehicleVersionEditVm
            {
                Id = vehicleVersion.Id,
                VehicleModelId = vehicleVersion.VehicleModelId,
                ModelYear = vehicleVersion.ModelYear,
                Name = vehicleVersion.Name,
                ImageUrl = vehicleVersion.ImageUrl
            };

            await LoadVehicleModelSelectListAsync(model.VehicleModelId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VehicleVersionEditVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadVehicleModelSelectListAsync(model.VehicleModelId);

                return View(model);
            }

            try
            {
                var vehicleVersion =
                    await _vehicleVersionManager.GetByIdAsync(model.Id);

                if (vehicleVersion == null)
                {
                    TempData["ErrorMessage"] = "Araç versiyonu bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                vehicleVersion.VehicleModelId = model.VehicleModelId;
                vehicleVersion.ModelYear = model.ModelYear;
                vehicleVersion.Name = model.Name;
                vehicleVersion.ImageUrl = model.ImageUrl;

                await _vehicleVersionManager.UpdateAsync(vehicleVersion);

                TempData["SuccessMessage"] =
                    "Araç versiyonu başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadVehicleModelSelectListAsync(model.VehicleModelId);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var vehicleVersion =
                await _vehicleVersionManager.GetByIdAsync(id);

            if (vehicleVersion == null)
            {
                TempData["ErrorMessage"] = "Araç versiyonu bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            await _vehicleVersionManager.DeleteAsync(vehicleVersion);

            TempData["SuccessMessage"] =
                "Araç versiyonu başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadVehicleModelSelectListAsync(
            int selectedVehicleModelId = 0)
        {
            var vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            var brands =
                await _brandManager.GetAllAsync();

            var vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            var selectItems = vehicleModels
                .Select(vehicleModel =>
                {
                    var brand = brands
                        .FirstOrDefault(x => x.Id == vehicleModel.BrandId);

                    var vehicleType = vehicleTypes
                        .FirstOrDefault(x => x.Id == vehicleModel.VehicleTypeId);

                    return new
                    {
                        Id = vehicleModel.Id,
                        Name =
                            $"{brand?.Name ?? "-"} - {vehicleType?.Name ?? "-"} - {vehicleModel.Name}"
                    };
                })
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.VehicleModels = new SelectList(
                selectItems,
                "Id",
                "Name",
                selectedVehicleModelId);
        }
    }
}