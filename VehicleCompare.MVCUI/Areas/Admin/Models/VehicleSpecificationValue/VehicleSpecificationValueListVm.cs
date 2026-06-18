namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleSpecificationValue
{
    public class VehicleSpecificationValueListVm
    {
        public int Id { get; set; }

        public string VehicleVersionName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string SpecificationName { get; set; } = string.Empty;

        public string? Unit { get; set; }

        public string ValueTypeName { get; set; } = string.Empty;

        public string DisplayValue { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}