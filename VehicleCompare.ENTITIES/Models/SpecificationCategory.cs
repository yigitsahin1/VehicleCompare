using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleCompare.ENTITIES.Models
{
    public class SpecificationCategory : BaseEntity
    {
        public SpecificationCategory()
        {
            SpecificationDefinitions = new List<SpecificationDefinition>();
        }

        public string Name { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        // Relational Properties
        public int VehicleTypeId { get; set; }

        public VehicleType VehicleType { get; set; } = null!;

        public List<SpecificationDefinition> SpecificationDefinitions { get; set; }
    }
}
