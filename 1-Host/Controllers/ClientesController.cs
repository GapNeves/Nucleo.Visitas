using Microsoft.AspNetCore.Mvc;
using Nucleo.Visitas.AppService.DTOs;
using Nucleo.Visitas.AppService.Interfaces;

namespace Nucleo.Visitas.Host.Controllers;

/// <summary>
/// Controller responsável pelo gerenciamento de clientes
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteAppService _service;

    public ClientesController(IClienteAppService service)
    {
        _service = service;
    }
    /// <summary>
    /// Cria um novo cliente
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteDto>> Criar([FromBody] CreateClienteDto dto)
    {
        try
        {
            var resultado = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = resultado.Id }, resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    /// <summary>
    /// Lista todos os clientes
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClienteDto>>> Listar()
    {
        var resultado = await _service.ListarAsync();
        return Ok(resultado);
    }

    /// <summary>
    /// Obtém um cliente pelo ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> GetById(int id)
    {
        try
        {
            var resultado = await _service.GetByIdAsync(id);
            return Ok(resultado);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Atualiza um cliente existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> Atualizar(int id, [FromBody] UpdateClienteDto dto)
    {
        try
        {
            var resultado = await _service.AtualizarAsync(id, dto);
            return Ok(resultado);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    /// <summary>
    /// Deleta um cliente pelo ID
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deletar(int id)
    {
        try
        {
            await _service.DeletarAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
