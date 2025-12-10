using ProjectContratosApi.Models;

namespace ProjectContratosApi.Services
{
    public interface IContratoRepository
    {
        Task<IEnumerable<Contrato>> GetAllAsync();
        Task<Contrato?> GetByIdAsync(int id);
        Task<Contrato> AddAsync(Contrato contrato);
    }
}
