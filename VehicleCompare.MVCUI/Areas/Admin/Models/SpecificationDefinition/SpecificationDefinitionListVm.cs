namespace VehicleCompare.MVCUI.Areas.Admin.Models.SpecificationDefinition
{
    public class SpecificationDefinitionListVm
    {
        public int Id { get; set; }

        public string VehicleTypeName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Unit { get; set; }

        public int DisplayOrder { get; set; }

        public string ValueTypeName { get; set; } = string.Empty;

        public string ComparisonBehaviorName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}