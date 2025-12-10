using ProjectContratosApi.Common.Exceptions;
using ProjectContratosApi.Models;

namespace ProjectContratosApi.Services
{
    public class InMemoryContratoRepository : IContratoRepository
    {
        private readonly List<Contrato> _contratos = new();
        private int _nextId = 1;

        public InMemoryContratoRepository()
        {
            _contratos.Add(new Contrato
            {
                Id = _nextId++,
                Numero = "C-001",
                Entidad = "Alcaldía Municipal",
                Vigencia = 2024,
                Valor = 15000000m,
                FechaInicio = new DateTime(2024, 1, 1),
                FechaFin = new DateTime(2024, 12, 31)
            });
        }

        public Task<IEnumerable<Contrato>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Contrato>>(_contratos);
        }

        public Task<Contrato?> GetByIdAsync(int id)
        {
            var contrato = _contratos.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(contrato);
        }

        public Task<Contrato> AddAsync(Contrato contrato)
        {
            if (contrato.Entidad.Equals("ERROR_DB", StringComparison.OrdinalIgnoreCase))
            {
                throw new DatabaseException("Simulación de fallo en la base de datos.");

            }

            contrato.Id = _nextId++;
            _contratos.Add(contrato);

            return Task.FromResult(contrato);
        }
    }
}
