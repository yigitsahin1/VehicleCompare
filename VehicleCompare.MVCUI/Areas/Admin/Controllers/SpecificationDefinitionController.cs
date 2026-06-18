using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VehicleCompare.BLL.Managers.Abstracts;
using VehicleCompare.ENTITIES.Enums;
using VehicleCompare.MVCUI.Areas.Admin.Models.SpecificationDefinition;
using SpecificationCategoryEntity =
    VehicleCompare.ENTITIES.Models.SpecificationCategory;
using SpecificationDefinitionEntity =
    VehicleCompare.ENTITIES.Models.SpecificationDefinition;
using VehicleTypeEntity =
    VehicleCompare.ENTITIES.Models.VehicleType;

namespace VehicleCompare.MVCUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SpecificationDefinitionController : AdminBaseController
    {
        private readonly ISpecificationDefinitionManager _specificationDefinitionManager;
        private readonly ISpecificationCategoryManager _specificationCategoryManager;
        private readonly IVehicleTypeManager _vehicleTypeManager;

        public SpecificationDefinitionController(
            ISpecificationDefinitionManager specificationDefinitionManager,
            ISpecificationCategoryManager specificationCategoryManager,
            IVehicleTypeManager vehicleTypeManager)
        {
            _specificationDefinitionManager = specificationDefinitionManager;
            _specificationCategoryManager = specificationCategoryManager;
            _vehicleTypeManager = vehicleTypeManager;
        }

        public async Task<IActionResult> Index()
        {
            List<SpecificationDefinitionEntity> definitions =
                await _specificationDefinitionManager.GetAllAsync();

            List<SpecificationCategoryEntity> categories =
                await _specificationCategoryManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            List<SpecificationDefinitionListVm> model = definitions
                .Select(definition =>
                {
                    SpecificationCategoryEntity? category =
                        categories.FirstOrDefault(
                            x => x.Id == definition.SpecificationCategoryId);

                    VehicleTypeEntity? vehicleType = category == null
                        ? null
                        : vehicleTypes.FirstOrDefault(
                            x => x.Id == category.VehicleTypeId);

                    return new SpecificationDefinitionListVm
                    {
                        Id = definition.Id,
                        VehicleTypeName = vehicleType?.Name ?? "-",
                        CategoryName = category?.Name ?? "-",
                        Name = definition.Name,
                        Description = definition.Description,
                        Unit = definition.Unit,
                        DisplayOrder = definition.DisplayOrder,
                        ValueTypeName = GetValueTypeText(definition.ValueType),
                        ComparisonBehaviorName =
                            GetComparisonBehaviorText(definition.ComparisonBehavior),
                        Status = definition.Status.ToString(),
                        CreatedDate = definition.CreatedDate
                    };
                })
                .OrderBy(x => x.VehicleTypeName)
                .ThenBy(x => x.CategoryName)
                .ThenBy(x => x.DisplayOrder)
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
        public async Task<IActionResult> Create(
            SpecificationDefinitionCreateVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(
                    model.SpecificationCategoryId,
                    model.ValueType,
                    model.ComparisonBehavior);

                return View(model);
            }

            try
            {
                SpecificationDefinitionEntity definition =
                    new SpecificationDefinitionEntity
                    {
                        SpecificationCategoryId =
                            model.SpecificationCategoryId,
                        Name = model.Name,
                        Description = model.Description,
                        Unit = model.Unit,
                        DisplayOrder = model.DisplayOrder,
                        ValueType =
                            (SpecificationValueType)model.ValueType,
                        ComparisonBehavior =
                            (ComparisonBehavior)model.ComparisonBehavior
                    };

                await _specificationDefinitionManager.AddAsync(definition);

                TempData["SuccessMessage"] =
                    "Özellik tanımı başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadSelectListsAsync(
                    model.SpecificationCategoryId,
                    model.ValueType,
                    model.ComparisonBehavior);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            SpecificationDefinitionEntity? definition =
                await _specificationDefinitionManager.GetByIdAsync(id);

            if (definition == null)
            {
                TempData["ErrorMessage"] =
                    "Özellik tanımı bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            SpecificationDefinitionEditVm model =
                new SpecificationDefinitionEditVm
                {
                    Id = definition.Id,
                    SpecificationCategoryId =
                        definition.SpecificationCategoryId,
                    Name = definition.Name,
                    Description = definition.Description,
                    Unit = definition.Unit,
                    DisplayOrder = definition.DisplayOrder,
                    ValueType = (int)definition.ValueType,
                    ComparisonBehavior =
                        (int)definition.ComparisonBehavior
                };

            await LoadSelectListsAsync(
                model.SpecificationCategoryId,
                model.ValueType,
                model.ComparisonBehavior);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            SpecificationDefinitionEditVm model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(
                    model.SpecificationCategoryId,
                    model.ValueType,
                    model.ComparisonBehavior);

                return View(model);
            }

            try
            {
                SpecificationDefinitionEntity? definition =
                    await _specificationDefinitionManager.GetByIdAsync(model.Id);

                if (definition == null)
                {
                    TempData["ErrorMessage"] =
                        "Özellik tanımı bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                definition.SpecificationCategoryId =
                    model.SpecificationCategoryId;
                definition.Name = model.Name;
                definition.Description = model.Description;
                definition.Unit = model.Unit;
                definition.DisplayOrder = model.DisplayOrder;
                definition.ValueType =
                    (SpecificationValueType)model.ValueType;
                definition.ComparisonBehavior =
                    (ComparisonBehavior)model.ComparisonBehavior;

                await _specificationDefinitionManager.UpdateAsync(definition);

                TempData["SuccessMessage"] =
                    "Özellik tanımı başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadSelectListsAsync(
                    model.SpecificationCategoryId,
                    model.ValueType,
                    model.ComparisonBehavior);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            SpecificationDefinitionEntity? definition =
                await _specificationDefinitionManager.GetByIdAsync(id);

            if (definition == null)
            {
                TempData["ErrorMessage"] =
                    "Özellik tanımı bulunamadı.";

                return RedirectToAction(nameof(Index));
            }

            await _specificationDefinitionManager.DeleteAsync(definition);

            TempData["SuccessMessage"] =
                "Özellik tanımı başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectListsAsync(
            int selectedCategoryId = 0,
            int selectedValueType = 0,
            int selectedComparisonBehavior = 0)
        {
            List<SpecificationCategoryEntity> categories =
                await _specificationCategoryManager.GetAllAsync();

            List<VehicleTypeEntity> vehicleTypes =
                await _vehicleTypeManager.GetAllAsync();

            var categoryItems = categories
                .Select(category =>
                {
                    VehicleTypeEntity? vehicleType =
                        vehicleTypes.FirstOrDefault(
                            x => x.Id == category.VehicleTypeId);

                    return new
                    {
                        Id = category.Id,
                        Name =
                            $"{vehicleType?.Name ?? "-"} - {category.Name}"
                    };
                })
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.SpecificationCategories = new SelectList(
                categoryItems,
                "Id",
                "Name",
                selectedCategoryId);

            ViewBag.ValueTypes = new SelectList(
                GetValueTypeSelectItems(),
                "Value",
                "Text",
                selectedValueType);

            ViewBag.ComparisonBehaviors = new SelectList(
                GetComparisonBehaviorSelectItems(),
                "Value",
                "Text",
                selectedComparisonBehavior);
        }

        private static List<SelectListItem> GetValueTypeSelectItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = ((int)SpecificationValueType.Text).ToString(),
                    Text = "Metin"
                },
                new SelectListItem
                {
                    Value = ((int)SpecificationValueType.Number).ToString(),
                    Text = "Sayısal"
                },
                new SelectListItem
                {
                    Value = ((int)SpecificationValueType.Boolean).ToString(),
                    Text = "Evet / Hayır"
                }
            };
        }

        private static List<SelectListItem> GetComparisonBehaviorSelectItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = ((int)ComparisonBehavior.Neutral).ToString(),
                    Text = "Nötr / Sadece göster"
                },
                new SelectListItem
                {
                    Value = ((int)ComparisonBehavior.HigherIsBetter).ToString(),
                    Text = "Yüksek olan daha iyi"
                },
                new SelectListItem
                {
                    Value = ((int)ComparisonBehavior.LowerIsBetter).ToString(),
                    Text = "Düşük olan daha iyi"
                },
                new SelectListItem
                {
                    Value = ((int)ComparisonBehavior.TrueIsBetter).ToString(),
                    Text = "Var / Evet daha iyi"
                }
            };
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

        private static string GetComparisonBehaviorText(
            ComparisonBehavior comparisonBehavior)
        {
            return comparisonBehavior switch
            {
                ComparisonBehavior.Neutral => "Nötr / Sadece göster",
                ComparisonBehavior.HigherIsBetter => "Yüksek olan daha iyi",
                ComparisonBehavior.LowerIsBetter => "Düşük olan daha iyi",
                ComparisonBehavior.TrueIsBetter => "Var / Evet daha iyi",
                _ => "-"
            };
        }
    }
}