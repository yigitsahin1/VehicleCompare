namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleVersion
{
    public class VehicleVersionListVm
    {
        public int Id { get; set; }

        public string BrandName { get; set; } = string.Empty;

        public string VehicleTypeName { get; set; } = string.Empty;

        public string VehicleModelName { get; set; } = string.Empty;

        public int ModelYear { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}