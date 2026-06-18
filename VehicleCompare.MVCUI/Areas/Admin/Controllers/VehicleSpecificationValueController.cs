using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.ENTITIES.Enums;
using VehicleCompare.MVCUI.Areas.Admin.Models.VehicleSpecificationValue;
using BrandEntity =
    VehicleCompare.ENTITIES.Models.Brand;
using SpecificationCategoryEntity =
    VehicleCompare.ENTITIES.Models.SpecificationCategory;
using SpecificationDefinitionEntity =
    VehicleCompare.ENTITIES.Models.SpecificationDefinition;
using VehicleModelEntity =
    VehicleCompare.ENTITIES.Models.VehicleModel;
using VehicleSpecificationValueEntity =
    VehicleCompare.ENTITIES.Models.VehicleSpecificationValue;
using VehicleTypeEntity =
    VehicleCompare.ENTITIES.Models.VehicleType;
using VehicleVersionEntity =
    VehicleCompare.ENTITIES.Models.VehicleVersion;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VehicleSpecificationValueController : AdminBaseController
    {
        private readonly IVehicleSpecificationValueManager _vehicleSpecificationValueManager;
        private readonly IVehicleVersionManager _vehicleVersionManager;
        private readonly IVehicleModelManager _vehicleModelManager;
        private readonly IBrandManager _brandManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;
        private readonly ISpecificationDefinitionManager _specificationDefinitionManager;
        private readonly ISpecificationCategoryManager _specificationCategoryManager;

        public VehicleSpecificationValueController(
            IVehicleSpecificationValueManager vehicleSpecificationValueManager,
            IVehicleVersionManager vehicleVersionManager,
            IVehicleModelManager vehicleModelManager,
            IBrandManager brandManager,
            IVehicleTypeManager vehicleTypeManager,
            ISpecificationDefinitionManager specificationDefinitionManager,
            ISpecificationCategoryManager specificationCategoryManager)
        {
            _vehicleSpecificationValueManager =
                vehicleSpecificationValueManager;
            _vehicleVersionManager = vehicleVersionManager;
            _vehicleModelManager = vehicleModelManager;
            _brandManager = brandManager;
            _vehicleTypeManager = vehicleTypeManager;
            _specificationDefinitionManager =
                specificationDefinitionManager;
            _specificationCategoryManager =
                specificationCategoryManager;
        }

        public async Task<IActionResult> Index()
        {
            List<VehicleSpecificationValueEntity> values =
                await _vehicleSpecificationValueManager.GetAllAsync();

            List<VehicleVersionEntity> vehicleVersions =
                await _vehicleVersionManager.GetAllAsync();

            List<VehicleModelEntity> vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            List<BrandEntity> brands =
                await _brandManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            List<SpecificationDefinitionEntity> definitions =
                await _specificationDefinitionManager.GetAllAsync();

            List<SpecificationCategoryEntity> categories =
                await _specificationCategoryManager.GetAllAsync();

            List<VehicleSpecificationValueListVm> model = values
                .Select(value =>
                {
                    VehicleVersionEntity? vehicleVersion =
                        vehicleVersions.FirstOrDefault(
                            x => x.Id == value.VehicleVersionId);

                    VehicleModelEntity? vehicleModel =
                        vehicleVersion == null
                            ? null
                            : vehicleModels.FirstOrDefault(
                                x => x.Id == vehicleVersion.VehicleModelId);

                    BrandEntity? brand =
                        vehicleModel == null
                            ? null
                            : brands.FirstOrDefault(
                                x => x.Id == vehicleModel.BrandId);

                    VehicleTypeEntity? vehicleType =
                        vehicleModel == null
                            ? null
                            : vehicleTypes.FirstOrDefault(
                                x => x.Id == vehicleModel.VehicleTypeId);

                    SpecificationDefinitionEntity? definition =
                        definitions.FirstOrDefault(
                            x => x.Id == value.SpecificationDefinitionId);

                    SpecificationCategoryEntity? category =
                        definition == null
                            ? null
                            : categories.FirstOrDefault(
                                x => x.Id == definition.SpecificationCategoryId);

                    string vehicleVersionName =
                        vehicleVersion == null
                            ? "-"
                            : $"{brand?.Name ?? "-"} - {vehicleType?.Name ?? "-"} - {vehicleModel?.Name ?? "-"} - {vehicleVersion.ModelYear} - {vehicleVersion.Name}";

                    return new VehicleSpecificationValueListVm
                    {
                        Id = value.Id,
                        VehicleVersionName = vehicleVersionName,
                        CategoryName = category?.Name ?? "-",
                        SpecificationName = definition?.Name ?? "-",
                        Unit = definition?.Unit,
                        ValueTypeName = definition == null
                            ? "-"
                            : GetValueTypeText(definition.ValueType),
                        DisplayValue = GetDisplayValue(value, definition),
                        Status = value.Status.ToString(),
                        CreatedDate = value.CreatedDate
                    };
                })
                .OrderBy(x => x.VehicleVersionName)
                .ThenBy(x => x.CategoryName)
                .ThenBy(x => x.SpecificationName)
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
        public async Task<IActionResult> Create(
            VehicleSpecificationValueCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(
                    model.VehicleVersionId,
                    model.SpecificationDefinitionId);

                return View(model);
            }

            try
            {
                SpecificationDefinitionEntity? definition =
                    await _specificationDefinitionManager.GetByIdAsync(
                        model.SpecificationDefinitionId);

                if (definition == null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Özellik tanımı bulunamadı.");

                    await LoadSelectListsAsync(
                        model.VehicleVersionId,
                        model.SpecificationDefinitionId);

                    return View(model);
                }

                VehicleSpecificationValueEntity value =
                    new VehicleSpecificationValueEntity
                    {
                        VehicleVersionId = model.VehicleVersionId,
                        SpecificationDefinitionId =
                            model.SpecificationDefinitionId
                    };

                string? validationError = SetValueByType(
                    definition,
                    value,
                    model.TextValue,
                    model.NumericValue,
                    model.BooleanValue);

                if (validationError != null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        validationError);

                    await LoadSelectListsAsync(
                        model.VehicleVersionId,
                        model.SpecificationDefinitionId);

                    return View(model);
                }

                await _vehicleSpecificationValueManager.AddAsync(value);

                TempData["SuccessMessage"] =
                    "Araç özellik değeri başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadSelectListsAsync(
                    model.VehicleVersionId,
                    model.SpecificationDefinitionId);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            VehicleSpecificationValueEntity? value =
                await _vehicleSpecificationValueManager.GetByIdAsync(id);

            if (value == null)
            {
                TempData["ErrorMessage"] =
                    "Araç özellik değeri bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            VehicleSpecificationValueEditVm model =
                new VehicleSpecificationValueEditVm
                {
                    Id = value.Id,
                    VehicleVersionId = value.VehicleVersionId,
                    SpecificationDefinitionId =
                        value.SpecificationDefinitionId,
                    TextValue = value.TextValue,
                    NumericValue = value.NumericValue,
                    BooleanValue = value.BooleanValue
                };

            await LoadSelectListsAsync(
                model.VehicleVersionId,
                model.SpecificationDefinitionId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            VehicleSpecificationValueEditVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(
                    model.VehicleVersionId,
                    model.SpecificationDefinitionId);

                return View(model);
            }

            try
            {
                VehicleSpecificationValueEntity? value =
                    await _vehicleSpecificationValueManager.GetByIdAsync(
                        model.Id);

                if (value == null)
                {
                    TempData["ErrorMessage"] =
                        "Araç özellik değeri bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                SpecificationDefinitionEntity? definition =
                    await _specificationDefinitionManager.GetByIdAsync(
                        model.SpecificationDefinitionId);

                if (definition == null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Özellik tanımı bulunamadı.");

                    await LoadSelectListsAsync(
                        model.VehicleVersionId,
                        model.SpecificationDefinitionId);

                    return View(model);
                }

                value.VehicleVersionId = model.VehicleVersionId;
                value.SpecificationDefinitionId =
                    model.SpecificationDefinitionId;

                string? validationError = SetValueByType(
                    definition,
                    value,
                    model.TextValue,
                    model.NumericValue,
                    model.BooleanValue);

                if (validationError != null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        validationError);

                    await LoadSelectListsAsync(
                        model.VehicleVersionId,
                        model.SpecificationDefinitionId);

                    return View(model);
                }

                await _vehicleSpecificationValueManager.UpdateAsync(value);

                TempData["SuccessMessage"] =
                    "Araç özellik değeri başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadSelectListsAsync(
                    model.VehicleVersionId,
                    model.SpecificationDefinitionId);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            VehicleSpecificationValueEntity? value =
                await _vehicleSpecificationValueManager.GetByIdAsync(id);

            if (value == null)
            {
                TempData["ErrorMessage"] =
                    "Araç özellik değeri bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            await _vehicleSpecificationValueManager.DeleteAsync(value);

            TempData["SuccessMessage"] =
                "Araç özellik değeri başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectListsAsync(
            int selectedVehicleVersionId = 0,
            int selectedSpecificationDefinitionId = 0)
        {
            List<VehicleVersionEntity> vehicleVersions =
                await _vehicleVersionManager.GetAllAsync();

            List<VehicleModelEntity> vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            List<BrandEntity> brands =
                await _brandManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            List<SpecificationDefinitionEntity> definitions =
                await _specificationDefinitionManager.GetAllAsync();

            List<SpecificationCategoryEntity> categories =
                await _specificationCategoryManager.GetAllAsync();

            var vehicleVersionItems = vehicleVersions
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

            var definitionItems = definitions
                .Select(definition =>
                {
                    SpecificationCategoryEntity? category =
                        categories.FirstOrDefault(
                            x => x.Id == definition.SpecificationCategoryId);

                    VehicleTypeEntity? vehicleType = category == null
                        ? null
                        : vehicleTypes.FirstOrDefault(
                            x => x.Id == category.VehicleTypeId);

                    string unitText = string.IsNullOrWhiteSpace(definition.Unit)
                        ? string.Empty
                        : $" ({definition.Unit})";

                    return new
                    {
                        Id = definition.Id,
                        Name =
                            $"{vehicleType?.Name ?? "-"} - {category?.Name ?? "-"} - {definition.Name}{unitText}"
                    };
                })
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.VehicleVersions = new SelectList(
                vehicleVersionItems,
                "Id",
                "Name",
                selectedVehicleVersionId);

            ViewBag.SpecificationDefinitions = new SelectList(
                definitionItems,
                "Id",
                "Name",
                selectedSpecificationDefinitionId);
        }

        private static string? SetValueByType(
            SpecificationDefinitionEntity definition,
            VehicleSpecificationValueEntity value,
            string? textValue,
            decimal? numericValue,
            bool? booleanValue)
        {
            value.TextValue = null;
            value.NumericValue = null;
            value.BooleanValue = null;

            if (definition.ValueType == SpecificationValueType.Text)
            {
                if (string.IsNullOrWhiteSpace(textValue))
                {
                    return "Bu özellik için metin değeri girilmelidir.";
                }

                value.TextValue = textValue.Trim();

                return null;
            }

            if (definition.ValueType == SpecificationValueType.Number)
            {
                if (!numericValue.HasValue)
                {
                    return "Bu özellik için sayısal değer girilmelidir.";
                }

                value.NumericValue = numericValue.Value;

                return null;
            }

            if (definition.ValueType == SpecificationValueType.Boolean)
            {
                if (!booleanValue.HasValue)
                {
                    return "Bu özellik için evet / hayır değeri seçilmelidir.";
                }

                value.BooleanValue = booleanValue.Value;

                return null;
            }

            return "Geçerli bir değer türü bulunamadı.";
        }

        private static string GetDisplayValue(
            VehicleSpecificationValueEntity value,
            SpecificationDefinitionEntity? definition)
        {
            if (definition == null)
            {
                return "-";
            }

            if (definition.ValueType == SpecificationValueType.Text)
            {
                return value.TextValue ?? "-";
            }

            if (definition.ValueType == SpecificationValueType.Number)
            {
                if (!value.NumericValue.HasValue)
                {
                    return "-";
                }

                string numericText =
                    value.NumericValue.Value.ToString("0.####");

                return string.IsNullOrWhiteSpace(definition.Unit)
                    ? numericText
                    : $"{numericText} {definition.Unit}";
            }

            if (definition.ValueType == SpecificationValueType.Boolean)
            {
                if (!value.BooleanValue.HasValue)
                {
                    return "-";
                }

                return value.BooleanValue.Value ? "Evet" : "Hayır";
            }

            return "-";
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