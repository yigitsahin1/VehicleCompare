using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleCompare.ENTITIES.Models
{
    public class VehicleType : BaseEntity
    {
        public VehicleType()
        {
            VehicleModels = new List<VehicleModel>();
            SpecificationCategories = new List<SpecificationCategory>();
        }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Relational Properties
        public List<VehicleModel> VehicleModels { get; set; }

        public List<SpecificationCategory> SpecificationCategories { get; set; }
    }
}
