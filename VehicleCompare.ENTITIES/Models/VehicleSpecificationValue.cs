using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleCompare.ENTITIES.Models
{
    public class VehicleSpecificationValue : BaseEntity
    {
        public string? TextValue { get; set; }

        public decimal? NumericValue { get; set; }

        public bool? BooleanValue { get; set; }

        // Relational Properties
        public int VehicleVersionId { get; set; }

        public VehicleVersion VehicleVersion { get; set; } = null!;

        public int SpecificationDefinitionId { get; set; }

        public SpecificationDefinition SpecificationDefinition { get; set; } = null!;
    }
}