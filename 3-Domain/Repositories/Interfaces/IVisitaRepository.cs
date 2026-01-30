using Nucleo.Visitas.Domain.Entities;

namespace Nucleo.Visitas.Domain.Repositories.Interfaces
{
    public interface IVisitaRepository
    {
        Task<Visita> GetByIdAsync(int id);
        Task<IEnumerable<Visita>> ListarAsync();
        Task<IEnumerable<Visita>> ListarPorImovelAsync(int imovelId);
        Task<IEnumerable<Visita>> ListarPorClienteAsync(int clienteId);
        Task<IEnumerable<Visita>> ListarPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
        Task<bool> VerificarConflitosHorarioAsync(int imovelId, DateTime dataHora);
        Task<int> CriarAsync(Visita visita);
        Task AtualizarAsync(Visita visita);
    }
}
