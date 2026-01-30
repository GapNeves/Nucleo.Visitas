using Nucleo.Visitas.Domain.Entities;

namespace Nucleo.Visitas.Domain.Repositories.Interfaces
{
    public interface IImovelRepository
    {
        Task<Imovel> GetByIdAsync(int id);
        Task<int> CriarAsync(Imovel imovel);
        Task AtualizarAsync(Imovel imovel);
        Task DeletarAsync(int id);
        Task<IEnumerable<Imovel>> ListarAsync();
    }
}
