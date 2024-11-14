using AutoMapper;

namespace IERP.Application.Infrastructure.Mappers
{
    public class CoreMappingProfile : Profile
    {
        public CoreMappingProfile()
        {
            EntityToDtoMappingConfiguration();
            DtoToEntityMappingConfiguration();
            DtoToDtoMappingConfiguration();
        }
        private void EntityToDtoMappingConfiguration()
        {
        }

        private void DtoToEntityMappingConfiguration()
        {
        }
        private void DtoToDtoMappingConfiguration()
        {
        }
    }
}
