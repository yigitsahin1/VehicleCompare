using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleCompare.ENTITIES.Models
{
    public class Brand : BaseEntity
    {
        public Brand()
        {
            VehicleModels = new List<VehicleModel>();
        }

        public string Name { get; set; } = string.Empty;

        public string? LogoUrl { get; set; }

        // Relational Properties
        public List<VehicleModel> VehicleModels { get; set; }
    }
}
