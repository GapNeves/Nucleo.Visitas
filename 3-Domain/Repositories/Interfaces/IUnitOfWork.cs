
namespace Nucleo.Visitas.Domain.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IClienteRepository Clientes { get; }
        IImovelRepository Imoveis { get; }
        IVisitaRepository Visitas { get; }
        Task<int> SaveChangesAsync();
    }
}
