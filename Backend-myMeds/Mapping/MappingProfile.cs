using AutoMapper;
using Backend_myMeds.Models;

namespace Backend_myMeds.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Medicine, Medicine>();
        }
    }
}