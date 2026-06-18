using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.ENTITIES.Models;
using VehicleCompare.MVCUI.Areas.Admin.Models.VehicleModel;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VehicleModelController : AdminBaseController
    {
        private readonly IVehicleModelManager _vehicleModelManager;
        private readonly IBrandManager _brandManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;

        public VehicleModelController(
            IVehicleModelManager vehicleModelManager,
            IBrandManager brandManager,
            IVehicleTypeManager vehicleTypeManager)
        {
            _vehicleModelManager = vehicleModelManager;
            _brandManager = brandManager;
            _vehicleTypeManager = vehicleTypeManager;
        }

        public async Task<IActionResult> Index()
        {
            List<VehicleModel> vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            List<Brand> brands =
                await _brandManager.GetAllAsync();

            List<VehicleType> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            List<VehicleModelListVm> model = vehicleModels
                .Select(vehicleModel => new VehicleModelListVm
                {
                    Id = vehicleModel.Id,
                    Name = vehicleModel.Name,
                    BrandName = brands
                        .FirstOrDefault(x => x.Id == vehicleModel.BrandId)?
                        .Name ?? "-",
                    VehicleTypeName = vehicleTypes
                        .FirstOrDefault(x => x.Id == vehicleModel.VehicleTypeId)?
                        .Name ?? "-",
                    Status = vehicleModel.Status.ToString(),
                    CreatedDate = vehicleModel.CreatedDate
                })
                .OrderBy(x => x.BrandName)
                .ThenBy(x => x.VehicleTypeName)
                .ThenBy(x => x.Name)
                .ToList();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadSelectListsAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleModelCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(model.BrandId, model.VehicleTypeId);

                return View(model);
            }

            try
            {
                VehicleModel vehicleModel = new VehicleModel
                {
                    Name = model.Name,
                    BrandId = model.BrandId,
                    VehicleTypeId = model.VehicleTypeId
                };

                await _vehicleModelManager.AddAsync(vehicleModel);

                TempData["SuccessMessage"] =
                    "Araç modeli başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadSelectListsAsync(model.BrandId, model.VehicleTypeId);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            VehicleModel? vehicleModel =
                await _vehicleModelManager.GetByIdAsync(id);

            if (vehicleModel == null)
            {
                TempData["ErrorMessage"] = "Araç modeli bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            VehicleModelEditVm model = new VehicleModelEditVm
            {
                Id = vehicleModel.Id,
                Name = vehicleModel.Name,
                BrandId = vehicleModel.BrandId,
                VehicleTypeId = vehicleModel.VehicleTypeId
            };

            await LoadSelectListsAsync(model.BrandId, model.VehicleTypeId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VehicleModelEditVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(model.BrandId, model.VehicleTypeId);

                return View(model);
            }

            try
            {
                VehicleModel? vehicleModel =
                    await _vehicleModelManager.GetByIdAsync(model.Id);

                if (vehicleModel == null)
                {
                    TempData["ErrorMessage"] = "Araç modeli bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                vehicleModel.Name = model.Name;
                vehicleModel.BrandId = model.BrandId;
                vehicleModel.VehicleTypeId = model.VehicleTypeId;

                await _vehicleModelManager.UpdateAsync(vehicleModel);

                TempData["SuccessMessage"] =
                    "Araç modeli başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadSelectListsAsync(model.BrandId, model.VehicleTypeId);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            VehicleModel? vehicleModel =
                await _vehicleModelManager.GetByIdAsync(id);

            if (vehicleModel == null)
            {
                TempData["ErrorMessage"] = "Araç modeli bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            await _vehicleModelManager.DeleteAsync(vehicleModel);

            TempData["SuccessMessage"] =
                "Araç modeli başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectListsAsync(
            int selectedBrandId = 0,
            int selectedVehicleTypeId = 0)
        {
            List<Brand> brands = await _brandManager.GetAllAsync();

            List<VehicleType> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            ViewBag.Brands = new SelectList(
                brands.OrderBy(x => x.Name),
                "Id",
                "Name",
                selectedBrandId);

            ViewBag.VehicleTypes = new SelectList(
                vehicleTypes.OrderBy(x => x.Name),
                "Id",
                "Name",
                selectedVehicleTypeId);
        }
    }
}