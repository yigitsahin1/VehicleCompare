using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.ENTITIES.Enums;
using VehicleCompare.MVCUI.Models.Compare;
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

namespace VehicleCompare.MVCUI.Controllers
{
    public class CompareController : Controller
    {
        private readonly IVehicleVersionManager _vehicleVersionManager;
        private readonly IVehicleModelManager _vehicleModelManager;
        private readonly IBrandManager _brandManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;
        private readonly IVehicleSpecificationValueManager _vehicleSpecificationValueManager;
        private readonly ISpecificationDefinitionManager _specificationDefinitionManager;
        private readonly ISpecificationCategoryManager _specificationCategoryManager;

        public CompareController(
            IVehicleVersionManager vehicleVersionManager,
            IVehicleModelManager vehicleModelManager,
            IBrandManager brandManager,
            IVehicleTypeManager vehicleTypeManager,
            IVehicleSpecificationValueManager vehicleSpecificationValueManager,
            ISpecificationDefinitionManager specificationDefinitionManager,
            ISpecificationCategoryManager specificationCategoryManager)
        {
            _vehicleVersionManager = vehicleVersionManager;
            _vehicleModelManager = vehicleModelManager;
            _brandManager = brandManager;
            _vehicleTypeManager = vehicleTypeManager;
            _vehicleSpecificationValueManager =
                vehicleSpecificationValueManager;
            _specificationDefinitionManager =
                specificationDefinitionManager;
            _specificationCategoryManager =
                specificationCategoryManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int firstVehicleVersionId = 0,
            int secondVehicleVersionId = 0)
        {
            await LoadVehicleVersionSelectListAsync(
                firstVehicleVersionId,
                secondVehicleVersionId);

            ComparePageVm model = new ComparePageVm
            {
                FirstVehicleVersionId = firstVehicleVersionId,
                SecondVehicleVersionId = secondVehicleVersionId
            };

            if (firstVehicleVersionId <= 0 ||
                secondVehicleVersionId <= 0)
            {
                return View(model);
            }

            List<VehicleVersionEntity> vehicleVersions =
                await _vehicleVersionManager.GetAllAsync();

            model.FirstVehicleVersionName =
                await GetVehicleVersionNameAsync(firstVehicleVersionId);

            model.SecondVehicleVersionName =
                await GetVehicleVersionNameAsync(secondVehicleVersionId);

            model.Rows = await BuildCompareRowsAsync(
                firstVehicleVersionId,
                secondVehicleVersionId);

            return View(model);
        }

        private async Task<List<CompareRowVm>> BuildCompareRowsAsync(
            int firstVehicleVersionId,
            int secondVehicleVersionId)
        {
            List<VehicleSpecificationValueEntity> allValues =
                await _vehicleSpecificationValueManager.GetAllAsync();

            List<SpecificationDefinitionEntity> definitions =
                await _specificationDefinitionManager.GetAllAsync();

            List<SpecificationCategoryEntity> categories =
                await _specificationCategoryManager.GetAllAsync();

            List<VehicleSpecificationValueEntity> firstValues =
                allValues
                    .Where(x => x.VehicleVersionId == firstVehicleVersionId)
                    .ToList();

            List<VehicleSpecificationValueEntity> secondValues =
                allValues
                    .Where(x => x.VehicleVersionId == secondVehicleVersionId)
                    .ToList();

            List<int> definitionIds = firstValues
                .Select(x => x.SpecificationDefinitionId)
                .Union(secondValues.Select(x => x.SpecificationDefinitionId))
                .Distinct()
                .ToList();

            List<CompareRowVm> rows = new List<CompareRowVm>();

            foreach (int definitionId in definitionIds)
            {
                SpecificationDefinitionEntity? definition =
                    definitions.FirstOrDefault(x => x.Id == definitionId);

                if (definition == null)
                {
                    continue;
                }

                SpecificationCategoryEntity? category =
                    categories.FirstOrDefault(
                        x => x.Id == definition.SpecificationCategoryId);

                VehicleSpecificationValueEntity? firstValue =
                    firstValues.FirstOrDefault(
                        x => x.SpecificationDefinitionId == definitionId);

                VehicleSpecificationValueEntity? secondValue =
                    secondValues.FirstOrDefault(
                        x => x.SpecificationDefinitionId == definitionId);

                CompareRowVm row = new CompareRowVm
                {
                    CategoryName = category?.Name ?? "-",
                    CategoryDisplayOrder = category?.DisplayOrder ?? 0,
                    SpecificationName = definition.Name,
                    SpecificationDisplayOrder = definition.DisplayOrder,
                    FirstValue = GetDisplayValue(firstValue, definition),
                    SecondValue = GetDisplayValue(secondValue, definition),
                    AdvantageText = GetAdvantageText(
                        firstValue,
                        secondValue,
                        definition)
                };

                rows.Add(row);
            }

            return rows
                .OrderBy(x => x.CategoryDisplayOrder)
                .ThenBy(x => x.CategoryName)
                .ThenBy(x => x.SpecificationDisplayOrder)
                .ThenBy(x => x.SpecificationName)
                .ToList();
        }

        private async Task LoadVehicleVersionSelectListAsync(
            int selectedFirstVehicleVersionId = 0,
            int selectedSecondVehicleVersionId = 0)
        {
            List<VehicleVersionEntity> vehicleVersions =
                await _vehicleVersionManager.GetAllAsync();

            List<VehicleModelEntity> vehicleModels =
                await _vehicleModelManager.GetAllAsync();

            List<BrandEntity> brands =
                await _brandManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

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

            ViewBag.FirstVehicleVersions = new SelectList(
                vehicleVersionItems,
                "Id",
                "Name",
                selectedFirstVehicleVersionId);

            ViewBag.SecondVehicleVersions = new SelectList(
                vehicleVersionItems,
                "Id",
                "Name",
                selectedSecondVehicleVersionId);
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

        private static string GetDisplayValue(
            VehicleSpecificationValueEntity? value,
            SpecificationDefinitionEntity definition)
        {
            if (value == null)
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

        private static string GetAdvantageText(
            VehicleSpecificationValueEntity? firstValue,
            VehicleSpecificationValueEntity? secondValue,
            SpecificationDefinitionEntity definition)
        {
            if (firstValue == null || secondValue == null)
            {
                return "-";
            }

            if (definition.ComparisonBehavior ==
                ComparisonBehavior.Neutral)
            {
                return "-";
            }

            if (definition.ComparisonBehavior ==
                ComparisonBehavior.HigherIsBetter)
            {
                if (!firstValue.NumericValue.HasValue ||
                    !secondValue.NumericValue.HasValue)
                {
                    return "-";
                }

                if (firstValue.NumericValue > secondValue.NumericValue)
                {
                    return "1. araç avantajlı";
                }

                if (secondValue.NumericValue > firstValue.NumericValue)
                {
                    return "2. araç avantajlı";
                }

                return "Eşit";
            }

            if (definition.ComparisonBehavior ==
                ComparisonBehavior.LowerIsBetter)
            {
                if (!firstValue.NumericValue.HasValue ||
                    !secondValue.NumericValue.HasValue)
                {
                    return "-";
                }

                if (firstValue.NumericValue < secondValue.NumericValue)
                {
                    return "1. araç avantajlı";
                }

                if (secondValue.NumericValue < firstValue.NumericValue)
                {
                    return "2. araç avantajlı";
                }

                return "Eşit";
            }

            if (definition.ComparisonBehavior ==
                ComparisonBehavior.TrueIsBetter)
            {
                if (!firstValue.BooleanValue.HasValue ||
                    !secondValue.BooleanValue.HasValue)
                {
                    return "-";
                }

                if (firstValue.BooleanValue == secondValue.BooleanValue)
                {
                    return "Eşit";
                }

                return firstValue.BooleanValue.Value
                    ? "1. araç avantajlı"
                    : "2. araç avantajlı";
            }

            return "-";
        }
    }
}