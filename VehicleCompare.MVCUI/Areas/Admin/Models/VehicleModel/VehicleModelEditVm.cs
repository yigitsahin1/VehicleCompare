using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleModel
{
    public class VehicleModelEditVm
    {
        public int Id { get; set; }

        [Display(Name = "Model Adı")]
        [Required(ErrorMessage = "Model adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Model adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Marka")]
        [Range(1, int.MaxValue, ErrorMessage = "Marka seçilmelidir.")]
        public int BrandId { get; set; }

        [Display(Name = "Araç Türü")]
        [Range(1, int.MaxValue, ErrorMessage = "Araç türü seçilmelidir.")]
        public int VehicleTypeId { get; set; }
    }
}