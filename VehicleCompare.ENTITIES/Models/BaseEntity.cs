using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VehicleCompare.ENTITIES.Enums;
using VehicleCompare.ENTITIES.Interfaces;

namespace VehicleCompare.ENTITIES.Models
{
    public class BaseEntity : IEntity
    {
            public BaseEntity()
            {
                CreatedDate = DateTime.Now;
                Status = DataStatus.Inserted;
            }

            public int Id { get; set; }

            public DateTime CreatedDate { get; set; }

            public DateTime? UpdatedDate { get; set; }

            public DateTime? DeletedDate { get; set; }

            public DataStatus Status { get; set; }
        
    }
}
