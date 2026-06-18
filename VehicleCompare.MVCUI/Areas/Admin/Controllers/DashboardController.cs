using Microsoft.AspNetCore.Mvc;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.MVCUI.Areas.Admin.Models.Dashboard;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : AdminBaseController
    {
        private readonly IBrandManager _brandManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;
        private readonly IVehicleModelManager _vehicleModelManager;
        private readonly IVehicleVersionManager _vehicleVersionManager;
        private readonly ISpecificationCategoryManager _specificationCategoryManager;
        private readonly ISpecificationDefinitionManager _specificationDefinitionManager;
        private readonly IVehicleSpecificationValueManager _vehicleSpecificationValueManager;

        public DashboardController(
            IBrandManager brandManager,
            IVehicleTypeManager vehicleTypeManager,
            IVehicleModelManager vehicleModelManager,
            IVehicleVersionManager vehicleVersionManager,
            ISpecificationCategoryManager specificationCategoryManager,
            ISpecificationDefinitionManager specificationDefinitionManager,
            IVehicleSpecificationValueManager vehicleSpecificationValueManager)
        {
            _brandManager = brandManager;
            _vehicleTypeManager = vehicleTypeManager;
            _vehicleModelManager = vehicleModelManager;
            _vehicleVersionManager = vehicleVersionManager;
            _specificationCategoryManager = specificationCategoryManager;
            _specificationDefinitionManager = specificationDefinitionManager;
            _vehicleSpecificationValueManager = vehicleSpecificationValueManager;
        }

        public async Task<IActionResult> Index()
        {
            DashboardIndexVm model = new DashboardIndexVm
            {
                BrandCount = (await _brandManager.GetAllAsync()).Count,
                VehicleTypeCount = (await _vehicleTypeManager.GetAllAsync()).Count,
                VehicleModelCount = (await _vehicleModelManager.GetAllAsync()).Count,
                VehicleVersionCount = (await _vehicleVersionManager.GetAllAsync()).Count,

                SpecificationCategoryCount = (await _specificationCategoryManager.GetAllAsync()).Count,
                SpecificationDefinitionCount = (await _specificationDefinitionManager.GetAllAsync()).Count,
                VehicleSpecificationValueCount = (await _vehicleSpecificationValueManager.GetAllAsync()).Count
            };

            return View(model);
        }
    }
}