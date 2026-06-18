namespace VehicleCompare.MVCUI.Models.Compare
{
    public class CompareRowVm
    {
        public string CategoryName { get; set; } = string.Empty;

        public int CategoryDisplayOrder { get; set; }

        public string SpecificationName { get; set; } = string.Empty;

        public int SpecificationDisplayOrder { get; set; }

        public string FirstValue { get; set; } = string.Empty;

        public string SecondValue { get; set; } = string.Empty;

        public string AdvantageText { get; set; } = string.Empty;
    }
}