using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.SpecificationDefinition
{
    public class SpecificationDefinitionEditVm
    {
        public int Id { get; set; }

        [Display(Name = "Özellik Kategorisi")]
        [Range(1, int.MaxValue, ErrorMessage = "Özellik kategorisi seçilmelidir.")]
        public int SpecificationCategoryId { get; set; }

        [Display(Name = "Özellik Adı")]
        [Required(ErrorMessage = "Özellik adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Özellik adı en fazla 150 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Description { get; set; }

        [Display(Name = "Birim")]
        [StringLength(50, ErrorMessage = "Birim en fazla 50 karakter olabilir.")]
        public string? Unit { get; set; }

        [Display(Name = "Görüntüleme Sırası")]
        [Range(0, int.MaxValue, ErrorMessage = "Görüntüleme sırası negatif olamaz.")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Değer Türü")]
        [Range(1, 3, ErrorMessage = "Değer türü seçilmelidir.")]
        public int ValueType { get; set; }

        [Display(Name = "Karşılaştırma Davranışı")]
        [Range(1, 4, ErrorMessage = "Karşılaştırma davranışı seçilmelidir.")]
        public int ComparisonBehavior { get; set; }
    }
}