using Nucleo.Visitas.AppService.DTOs;

namespace Nucleo.Visitas.AppService.Interfaces;

public interface IImovelAppService
{
    Task<ImovelDto> CriarAsync(CreateImovelDto dto);
    Task<ImovelDto> GetByIdAsync(int id);
    Task AtualizarAsync(int id, UpdateImovelDto dto);
    Task DeletarAsync(int id);
    Task<IEnumerable<ImovelDto>> ListarAsync();
}
