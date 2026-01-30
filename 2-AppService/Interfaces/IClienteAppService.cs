using Nucleo.Visitas.AppService.DTOs;

namespace Nucleo.Visitas.AppService.Interfaces;

public interface IClienteAppService
{
    Task<ClienteDto> CriarAsync(CreateClienteDto dto);
    Task<IEnumerable<ClienteDto>> ListarAsync();
    Task<ClienteDto> GetByIdAsync(int id);
    Task<ClienteDto> AtualizarAsync(int id, UpdateClienteDto dto);
    Task DeletarAsync(int id);
}
