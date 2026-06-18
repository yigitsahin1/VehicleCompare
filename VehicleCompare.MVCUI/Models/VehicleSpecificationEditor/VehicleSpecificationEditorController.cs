using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.ENTITIES.Enums;
using VehicleCompare.MVCUI.Areas.Admin.Models.VehicleSpecificationEditor;
using BrandEntity = VehicleCompare.ENTITIES.Models.Brand;
using SpecificationCategoryEntity = VehicleCompare.ENTITIES.Models.SpecificationCategory;
using SpecificationDefinitionEntity = VehicleCompare.ENTITIES.Models.SpecificationDefinition;
using VehicleModelEntity = VehicleCompare.ENTITIES.Models.VehicleModel;
using VehicleSpecificationValueEntity = VehicleCompare.ENTITIES.Models.VehicleSpecificationValue;
using VehicleTypeEntity = VehicleCompare.ENTITIES.Models.VehicleType;
using VehicleVersionEntity = VehicleCompare.ENTITIES.Models.VehicleVersion;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VehicleSpecificationEditorController : Controller
    {
        private readonly IVehicleVersionManager _vehicleVersionManager;
        private readonly IVehicleModelManager _vehicleModelManager;
        private readonly IBrandManager _brandManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;
        private readonly ISpecificationCategoryManager _specificationCategoryManager;
        private readonly ISpecificationDefinitionManager _specificationDefinitionManager;
        private readonly IVehicleSpecificationValueManager _vehicleSpecificationValueManager;

        public VehicleSpecificationEditorController(
            IVehicleVersionManager vehicleVersionManager,
            IVehicleModelManager vehicleModelManager,
            IBrandManager brandManager,
            IVehicleTypeManager vehicleTypeManager,
            ISpecificationCategoryManager specificationCategoryManager,
            ISpecificationDefinitionManager specificationDefinitionManager,
            IVehicleSpecificationValueManager vehicleSpecificationValueManager)
        {
            _vehicleVersionManager = vehicleVersionManager;
            _vehicleModelManager = vehicleModelManager;
            _brandManager = brandManager;
            _vehicleTypeManager = vehicleTypeManager;
            _specificationCategoryManager = specificationCategoryManager;
            _specificationDefinitionManager = specificationDefinitionManager;
            _vehicleSpecificationValueManager = vehicleSpecificationValueManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int vehicleVersionId = 0)
        {
            await LoadVehicleVersionSelectListAsync(vehicleVersionId);

            VehicleSpecificationEditorPageVm model =
                new VehicleSpecificationEditorPageVm
                {
                    VehicleVersionId = vehicleVersionId
                };

            if (vehicleVersionId <= 0)
            {
                return View(model);
            }

            model.VehicleVersionName =
                await GetVehicleVersionNameAsync(vehicleVersionId);

            model.Rows = await BuildRowsAsync(vehicleVersionId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(
            VehicleSpecificationEditorPageVm model)
        {
            if (model.VehicleVersionId <= 0)
            {
                TempData["ErrorMessage"] = "Araç versiyonu seçilmelidir.";

                return RedirectToAction(nameof(Index));
            }

            List<VehicleSpecificationValueEntity> existingValues =
                await _vehicleSpecificationValueManager.WhereAsync(
                    x => x.VehicleVersionId == model.VehicleVersionId);

            foreach (VehicleSpecificationEditorRowVm row in model.Rows)
            {
                bool hasValue = HasValue(row);

                if (!hasValue)
                {
                    continue;
                }

                VehicleSpecificationValueEntity? existingValue =
                    existingValues.FirstOrDefault(
                        x => x.SpecificationDefinitionId ==
                             row.SpecificationDefinitionId);

                if (existingValue == null)
                {
                    VehicleSpecificationValueEntity newValue =
                        new VehicleSpecificationValueEntity
                        {
                            VehicleVersionId = model.VehicleVersionId,
                            SpecificationDefinitionId =
                                row.SpecificationDefinitionId
                        };

                    SetValue(newValue, row);

                    await _vehicleSpecificationValueManager.AddAsync(newValue);
                }
                else
                {
                    SetValue(existingValue, row);

                    await _vehicleSpecificationValueManager.UpdateAsync(
                        existingValue);
                }
            }

            TempData["SuccessMessage"] =
                "Araç teknik detayları başarıyla kaydedildi.";

            return RedirectToAction(
                nameof(Index),
                new { vehicleVersionId = model.VehicleVersionId });
        }

        private async Task<List<VehicleSpecificationEditorRowVm>> BuildRowsAsync(
            int vehicleVersionId)
        {
            VehicleVersionEntity? vehicleVersion =
                (await _vehicleVersionManager.GetAllAsync())
                .FirstOrDefault(x => x.Id == vehicleVersionId);

            if (vehicleVersion == null)
            {
                return new List<VehicleSpecificationEditorRowVm>();
            }

            VehicleModelEntity? vehicleModel =
                (await _vehicleModelManager.GetAllAsync())
                .FirstOrDefault(x => x.Id == vehicleVersion.VehicleModelId);

            if (vehicleModel == null)
            {
                return new List<VehicleSpecificationEditorRowVm>();
            }

            List<SpecificationCategoryEntity> categories =
                (await _specificationCategoryManager.GetAllAsync())
                .Where(x => x.VehicleTypeId == vehicleModel.VehicleTypeId)
                .ToList();

            List<int> categoryIds = categories
                .Select(x => x.Id)
                .ToList();

            List<SpecificationDefinitionEntity> definitions =
                (await _specificationDefinitionManager.GetAllAsync())
                .Where(x => categoryIds.Contains(x.SpecificationCategoryId))
                .ToList();

            List<VehicleSpecificationValueEntity> values =
                await _vehicleSpecificationValueManager.WhereAsync(
                    x => x.VehicleVersionId == vehicleVersionId);

            List<VehicleSpecificationEditorRowVm> rows = definitions
                .Select(definition =>
                {
                    SpecificationCategoryEntity? category =
                        categories.FirstOrDefault(
                            x => x.Id == definition.SpecificationCategoryId);

                    VehicleSpecificationValueEntity? value =
                        values.FirstOrDefault(
                            x => x.SpecificationDefinitionId == definition.Id);

                    return new VehicleSpecificationEditorRowVm
                    {
                        SpecificationDefinitionId = definition.Id,
                        CategoryName = category?.Name ?? "-",
                        CategoryDisplayOrder = category?.DisplayOrder ?? 0,
                        SpecificationName = definition.Name,
                        SpecificationDisplayOrder = definition.DisplayOrder,
                        Unit = definition.Unit,
                        ValueType = (int)definition.ValueType,
                        ValueTypeName = GetValueTypeText(definition.ValueType),
                        TextValue = value?.TextValue,
                        NumericValue = value?.NumericValue,
                        BooleanValue = value?.BooleanValue
                    };
                })
                .OrderBy(x => x.CategoryDisplayOrder)
                .ThenBy(x => x.CategoryName)
                .ThenBy(x => x.SpecificationDisplayOrder)
                .ThenBy(x => x.SpecificationName)
                .ToList();

            return rows;
        }

        private async Task LoadVehicleVersionSelectListAsync(
            int selectedVehicleVersionId = 0)
        {
            List<VehicleVersionEntity> vehicleVersions =
                await _vehicleVersionManager.GetAllAsync();

            List<VehicleModelEntity> vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            List<BrandEntity> brands =
                await _brandManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            var items = vehicleVersions
                .Select(vehicleVersion =>
                {
                    VehicleModelEntity? vehicleModel =
                        vehicleModels.FirstOrDefault(
                            x => x.Id == vehicleVersion.VehicleModelId);

                    BrandEntity? brand = vehicleModel == null
                        ? null
                        : brands.FirstOrDefault(
                            x => x.Id == vehicleModel.BrandId);

                    VehicleTypeEntity? vehicleType = vehicleModel == null
                        ? null
                        : vehicleTypes.FirstOrDefault(
                            x => x.Id == vehicleModel.VehicleTypeId);

                    return new
                    {
                        Id = vehicleVersion.Id,
                        Name =
                            $"{brand?.Name ?? "-"} - {vehicleType?.Name ?? "-"} - {vehicleModel?.Name ?? "-"} - {vehicleVersion.ModelYear} - {vehicleVersion.Name}"
                    };
                })
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.VehicleVersions = new SelectList(
                items,
                "Id",
                "Name",
                selectedVehicleVersionId);
        }

        private async Task<string> GetVehicleVersionNameAsync(
            int vehicleVersionId)
        {
            List<VehicleVersionEntity> vehicleVersions =
                await _vehicleVersionManager.GetAllAsync();

            List<VehicleModelEntity> vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            List<BrandEntity> brands =
                await _brandManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            VehicleVersionEntity? vehicleVersion =
                vehicleVersions.FirstOrDefault(x => x.Id == vehicleVersionId);

            if (vehicleVersion == null)
            {
                return "-";
            }

            VehicleModelEntity? vehicleModel =
                vehicleModels.FirstOrDefault(
                    x => x.Id == vehicleVersion.VehicleModelId);

            BrandEntity? brand = vehicleModel == null
                ? null
                : brands.FirstOrDefault(x => x.Id == vehicleModel.BrandId);

            VehicleTypeEntity? vehicleType = vehicleModel == null
                ? null
                : vehicleTypes.FirstOrDefault(
                    x => x.Id == vehicleModel.VehicleTypeId);

            return $"{brand?.Name ?? "-"} - {vehicleType?.Name ?? "-"} - {vehicleModel?.Name ?? "-"} - {vehicleVersion.ModelYear} - {vehicleVersion.Name}";
        }

        private static bool HasValue(VehicleSpecificationEditorRowVm row)
        {
            if (row.ValueType == (int)SpecificationValueType.Text)
            {
                return !string.IsNullOrWhiteSpace(row.TextValue);
            }

            if (row.ValueType == (int)SpecificationValueType.Number)
            {
                return row.NumericValue.HasValue;
            }

            if (row.ValueType == (int)SpecificationValueType.Boolean)
            {
                return row.BooleanValue.HasValue;
            }

            return false;
        }

        private static void SetValue(
            VehicleSpecificationValueEntity value,
            VehicleSpecificationEditorRowVm row)
        {
            value.TextValue = null;
            value.NumericValue = null;
            value.BooleanValue = null;

            if (row.ValueType == (int)SpecificationValueType.Text)
            {
                value.TextValue = row.TextValue?.Trim();
            }
            else if (row.ValueType == (int)SpecificationValueType.Number)
            {
                value.NumericValue = row.NumericValue;
            }
            else if (row.ValueType == (int)SpecificationValueType.Boolean)
            {
                value.BooleanValue = row.BooleanValue;
            }
        }

        private static string GetValueTypeText(
            SpecificationValueType valueType)
        {
            return valueType switch
            {
                SpecificationValueType.Text => "Metin",
                SpecificationValueType.Number => "Sayısal",
                SpecificationValueType.Boolean => "Evet / Hayır",
                _ => "-"
            };
        }
    }
}