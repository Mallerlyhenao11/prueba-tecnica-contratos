using ProjectContratosApi.Common.Exceptions;
using ProjectContratosApi.DTOs;
using ProjectContratosApi.Models;
using AutoMapper;

namespace ProjectContratosApi.Services
{
    public class ContratoService
    {
        private readonly IContratoRepository _repository;
        private readonly IMapper _mapper;

        public ContratoService(IContratoRepository repo, IMapper mapper)
        {
            _repository = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ContratoReadDto>> GetAll()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ContratoReadDto>>(data);
        }

        public async Task<ContratoReadDto> Create(ContratoCreateDto dto)
        {
            if (dto.Vigencia < 2020 || dto.Vigencia > 2025)
                throw new ValidationException("La Vigencia debe estar entre 2020 y 2025.");

            if (dto.FechaFin < dto.FechaInicio)
                throw new ValidationException("La FechaFin no puede ser menor que FechaInicio.");

            if (string.IsNullOrWhiteSpace(dto.Entidad))
                throw new ValidationException("La Entidad no puede estar vacía.");

            var contrato = _mapper.Map<Contrato>(dto);

            var created = await _repository.AddAsync(contrato);

            return _mapper.Map<ContratoReadDto>(created);
        }
    }
}
