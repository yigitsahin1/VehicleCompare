using VehicleCompare.DAL.Contexts;
using VehicleCompare.DAL.Repositories.Abstracts;
using VehicleCompare.ENTITIES.Models;

namespace VehicleCompare.DAL.Repositories.Concretes
{
    public class SpecificationDefinitionRepository
        : BaseRepository<SpecificationDefinition>,
          ISpecificationDefinitionRepository
    {
        public SpecificationDefinitionRepository(
            VehicleCompareContext context)
            : base(context)
        {
        }
    }
}