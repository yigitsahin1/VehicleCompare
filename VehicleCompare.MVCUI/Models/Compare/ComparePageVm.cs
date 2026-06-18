using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Models.Compare
{
    public class ComparePageVm
    {
        [Display(Name = "1. Araç Versiyonu")]
        public int FirstVehicleVersionId { get; set; }

        [Display(Name = "2. Araç Versiyonu")]
        public int SecondVehicleVersionId { get; set; }

        public string FirstVehicleVersionName { get; set; } = string.Empty;

        public string SecondVehicleVersionName { get; set; } = string.Empty;

        public List<CompareRowVm> Rows { get; set; } = new List<CompareRowVm>();

        public bool HasComparison =>
            FirstVehicleVersionId > 0 &&
            SecondVehicleVersionId > 0 &&
            Rows.Any();
    }
}