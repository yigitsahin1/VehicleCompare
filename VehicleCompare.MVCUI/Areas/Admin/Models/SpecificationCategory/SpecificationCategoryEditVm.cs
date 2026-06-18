using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.SpecificationCategory
{
    public class SpecificationCategoryEditVm
    {
        public int Id { get; set; }

        [Display(Name = "Araç Türü")]
        [Range(1, int.MaxValue, ErrorMessage = "Araç türü seçilmelidir.")]
        public int VehicleTypeId { get; set; }

        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Görüntüleme Sırası")]
        [Range(0, int.MaxValue, ErrorMessage = "Görüntüleme sırası negatif olamaz.")]
        public int DisplayOrder { get; set; }
    }
}