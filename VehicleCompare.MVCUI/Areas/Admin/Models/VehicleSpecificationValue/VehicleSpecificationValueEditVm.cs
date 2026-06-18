using System.ComponentModel.DataAnnotations;

namespace VehicleCompare.MVCUI.Areas.Admin.Models.VehicleSpecificationValue
{
    public class VehicleSpecificationValueEditVm
    {
        public int Id { get; set; }

        [Display(Name = "Araç Versiyonu")]
        [Range(1, int.MaxValue, ErrorMessage = "Araç versiyonu seçilmelidir.")]
        public int VehicleVersionId { get; set; }

        [Display(Name = "Özellik Tanımı")]
        [Range(1, int.MaxValue, ErrorMessage = "Özellik tanımı seçilmelidir.")]
        public int SpecificationDefinitionId { get; set; }

        [Display(Name = "Metin Değeri")]
        [StringLength(1000, ErrorMessage = "Metin değeri en fazla 1000 karakter olabilir.")]
        public string? TextValue { get; set; }

        [Display(Name = "Sayısal Değer")]
        public decimal? NumericValue { get; set; }

        [Display(Name = "Mantıksal Değer")]
        public bool? BooleanValue { get; set; }
    }
}