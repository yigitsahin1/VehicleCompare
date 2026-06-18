using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleVersion
{
    public class VehicleVersionEditVm
    {
        public int Id { get; set; }

        [Display(Name = "Araç Modeli")]
        [Range(1, int.MaxValue, ErrorMessage = "Araç modeli seçilmelidir.")]
        public int VehicleModelId { get; set; }

        [Display(Name = "Model Yılı")]
        [Range(1950, 2100, ErrorMessage = "Geçerli bir model yılı girilmelidir.")]
        public int ModelYear { get; set; }

        [Display(Name = "Versiyon Adı")]
        [Required(ErrorMessage = "Versiyon adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Versiyon adı en fazla 150 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Görsel Url")]
        [StringLength(500, ErrorMessage = "Görsel Url en fazla 500 karakter olabilir.")]
        public string? ImageUrl { get; set; }
    }
}