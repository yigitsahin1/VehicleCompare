using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleCompare.ENTITIES.Models
{
    public class VehicleModel : BaseEntity
    {
        public VehicleModel() 
        {
            VehicleVersions = new List<VehicleVersion>();
        }
        public string Name { get; set; } = string.Empty;

        // Relational Properties
        public int BrandId { get; set; }

        public Brand Brand { get; set; } = null!;

        public int VehicleTypeId { get; set; }

        public VehicleType VehicleType { get; set; } = null!;

        // Relational Properties
        public List<VehicleVersion> VehicleVersions { get; set; }
    }
}
