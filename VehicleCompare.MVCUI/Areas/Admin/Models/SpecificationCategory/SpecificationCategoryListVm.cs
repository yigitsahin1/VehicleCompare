namespace VehicleCompare.MVCUI.Areas.Admin.Models.SpecificationCategory
{
    public class SpecificationCategoryListVm
    {
        public int Id { get; set; }

        public string VehicleTypeName { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}