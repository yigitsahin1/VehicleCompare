using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleType
{
    public class VehicleTypeEditVm
    {
        public int Id { get; set; }

        [Display(Name = "Araç Türü Adı")]
        [Required(ErrorMessage = "Araç türü adı boş bırakılamaz.")]
        [StringLength(50, ErrorMessage = "Araç türü adı en fazla 50 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
        public string? Description { get; set; }
    }
}