using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleCompare.ENTITIES.Enums;

namespace VehicleCompare.ENTITIES.Interfaces
{
    public interface IEntity
    {
        int Id { get; set; }

        DateTime CreatedDate { get; set; }

        DateTime? UpdatedDate { get; set; }

        DateTime? DeletedDate { get; set; }

        DataStatus Status { get; set; }
    }
}