namespace VehicleCompare.MVCUI.Areas.Admin.Models.Dashboard
{
    public class DashboardIndexVm
    {
        public int BrandCount { get; set; }
        public int VehicleTypeCount { get; set; }
        public int VehicleModelCount { get; set; }
        public int VehicleVersionCount { get; set; }

        public int SpecificationCategoryCount { get; set; }
        public int SpecificationDefinitionCount { get; set; }
        public int VehicleSpecificationValueCount { get; set; }
    }
}