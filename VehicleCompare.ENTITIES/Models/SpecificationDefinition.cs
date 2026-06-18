using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using VehicleCompare.ENTITIES.Enums;

namespace VehicleCompare.ENTITIES.Models
{
    public class SpecificationDefinition : BaseEntity
    {
        public SpecificationDefinition()
        {
            VehicleSpecificationValues = new List<VehicleSpecificationValue>();
        }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Unit { get; set; }

        public int DisplayOrder { get; set; }

        public SpecificationValueType ValueType { get; set; }

        public ComparisonBehavior ComparisonBehavior { get; set; }

        // Relational Properties
        public int SpecificationCategoryId { get; set; }

        public SpecificationCategory SpecificationCategory { get; set; } = null!;

        public List<VehicleSpecificationValue> VehicleSpecificationValues { get; set; }
    }
}
