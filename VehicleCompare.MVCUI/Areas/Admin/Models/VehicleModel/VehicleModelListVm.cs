namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleModel
{
    public class VehicleModelListVm
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string BrandName { get; set; } = string.Empty;

        public string VehicleTypeName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}