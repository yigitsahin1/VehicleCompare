namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleSpecificationEditor
{
    public class VehicleSpecificationEditorRowVm
    {
        public int SpecificationDefinitionId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int CategoryDisplayOrder { get; set; }

        public string SpecificationName { get; set; } = string.Empty;

        public int SpecificationDisplayOrder { get; set; }

        public string? Unit { get; set; }

        public int ValueType { get; set; }

        public string ValueTypeName { get; set; } = string.Empty;

        public string? TextValue { get; set; }

        public decimal? NumericValue { get; set; }

        public bool? BooleanValue { get; set; }
    }
}