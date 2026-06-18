using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleCompare.ENTITIES.Models
{
    public class VehicleVersion : BaseEntity
    {
        public VehicleVersion()
        {
            VehicleSpecificationValues = new List<VehicleSpecificationValue>();
        }

        public string Name { get; set; } = string.Empty;

        public int ModelYear { get; set; }

        public string? ImageUrl { get; set; }

        // Relational Properties
        public int VehicleModelId { get; set; }

        public VehicleModel VehicleModel { get; set; } = null!;

        public List<VehicleSpecificationValue> VehicleSpecificationValues { get; set; }
    }
}
