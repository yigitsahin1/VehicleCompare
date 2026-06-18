using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.Brand
{
    public class BrandEditVm
    {
        public int Id { get; set; }

        [Display(Name = "Marka Adı")]
        [Required(ErrorMessage = "Marka adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Marka adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Logo Url")]
        [StringLength(500, ErrorMessage = "Logo Url en fazla 500 karakter olabilir.")]
        public string? LogoUrl { get; set; }
    }
}