using AutoMapper;
using ProjectContratosApi.DTOs;
using ProjectContratosApi.Models;

namespace ProjectContratosApi.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ContratoCreateDto, Contrato>();
            CreateMap<Contrato, ContratoReadDto>();
        }
    }
}
