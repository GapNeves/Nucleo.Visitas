using Nucleo.Visitas.AppService.DTOs;

namespace Nucleo.Visitas.AppService.Interfaces;

public interface IVisitaAppService
{
    Task<VisitaDto> CriarAsync(CreateVisitaDto dto);
    Task<IEnumerable<VisitaDto>> ListarAsync(int? imovelId = null, int? clienteId = null, DateTime? dataInicio = null, DateTime? dataFim = null);
    Task<VisitaDto> GetByIdAsync(int id);
    Task MarcarRealizadaAsync(int id, string? feedback, bool foiAlugado);
    Task CancelarAsync(int id, string motivo);
}
