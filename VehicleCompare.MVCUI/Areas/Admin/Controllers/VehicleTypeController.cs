using Microsoft.AspNetCore.Mvc;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.ENTITIES.Models;
using VehicleCompare.MVCUI.Areas.Admin.Models.VehicleType;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VehicleTypeController : AdminBaseController
    {
        private readonly IVehicleTypeManager _vehicleTypeManager;

        public VehicleTypeController(
            IVehicleTypeManager vehicleTypeManager)
        {
            _vehicleTypeManager = vehicleTypeManager;
        }

        public async Task<IActionResult> Index()
        {
            List<VehicleType> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            vehicleTypes = vehicleTypes
                .OrderBy(x => x.Name)
                .ToList();

            return View(vehicleTypes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VehicleTypeCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                VehicleType vehicleType = new VehicleType
                {
                    Name = model.Name,
                    Description = model.Description
                };

                await _vehicleTypeManager.AddAsync(vehicleType);

                TempData["SuccessMessage"] =
                    "Araç türü başarıyla eklendi.";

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
            VehicleType? vehicleType =
                await _vehicleTypeManager.GetByIdAsync(id);

            if (vehicleType == null)
            {
                TempData["ErrorMessage"] = "Araç türü bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            VehicleTypeEditVm model = new VehicleTypeEditVm
            {
                Id = vehicleType.Id,
                Name = vehicleType.Name,
                Description = vehicleType.Description
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            VehicleTypeEditVm model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                VehicleType? vehicleType =
                    await _vehicleTypeManager.GetByIdAsync(model.Id);

                if (vehicleType == null)
                {
                    TempData["ErrorMessage"] = "Araç türü bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                vehicleType.Name = model.Name;
                vehicleType.Description = model.Description;

                await _vehicleTypeManager.UpdateAsync(vehicleType);

                TempData["SuccessMessage"] =
                    "Araç türü başarıyla güncellendi.";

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
            VehicleType? vehicleType =
                await _vehicleTypeManager.GetByIdAsync(id);

            if (vehicleType == null)
            {
                TempData["ErrorMessage"] = "Araç türü bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            await _vehicleTypeManager.DeleteAsync(vehicleType);

            TempData["SuccessMessage"] =
                "Araç türü başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}