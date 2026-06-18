using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleSpecificationEditor
{
    public class VehicleSpecificationEditorPageVm
    {
        [Display(Name = "Araç Versiyonu")]
        public int VehicleVersionId { get; set; }

        public string VehicleVersionName { get; set; } = string.Empty;

        public List<VehicleSpecificationEditorRowVm> Rows { get; set; }
            = new List<VehicleSpecificationEditorRowVm>();

        public bool HasSelectedVehicle => VehicleVersionId > 0;
    }
}