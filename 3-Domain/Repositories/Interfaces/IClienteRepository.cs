using Nucleo.Visitas.Domain.Entities;

namespace Nucleo.Visitas.Domain.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente> GetByIdAsync(int id);
        Task<Cliente> GetByEmailAsync(string email);
        Task<int> CriarAsync(Cliente cliente);
        Task AtualizarAsync(Cliente cliente);
        Task DeletarAsync(int id);
        Task<IEnumerable<Cliente>> ListarAsync();
    }
}
