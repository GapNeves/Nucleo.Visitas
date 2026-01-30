using Microsoft.AspNetCore.Mvc;
using Nucleo.Visitas.AppService.DTOs;
using Nucleo.Visitas.AppService.Interfaces;

namespace Nucleo.Visitas.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitasController : ControllerBase
{
    private readonly IVisitaAppService _service;

    public VisitasController(IVisitaAppService service)
    {
        _service = service;
    }

    /// Cria um novo agendamento de visita
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VisitaDto>> Criar([FromBody] CreateVisitaDto dto)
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

    /// Lista todas as visitas com filtros opcionais
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<VisitaDto>>> Listar(
        [FromQuery] int? imovelId = null,
        [FromQuery] int? clienteId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null)
    {
        var resultado = await _service.ListarAsync(imovelId, clienteId, dataInicio, dataFim);
        return Ok(resultado);
    }

    /// Obtém uma visita por ID
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VisitaDto>> GetById(int id)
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

    /// Marca uma visita como realizada
    [HttpPut("{id}/marcar-realizada")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MarcarRealizada(int id, [FromBody] MarcarVisitaRealizadaDto dto)
    {
        try
        {
            await _service.MarcarRealizadaAsync(id, dto.FeedbackCliente, dto.FoiAlugado);
            return NoContent();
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

    /// Cancela uma visita agendada
    [HttpDelete("{id}/cancelar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cancelar(int id, [FromBody] CancelarVisitaDto dto)
    {
        try
        {
            await _service.CancelarAsync(id, dto.MotivoCancelamento);
            return NoContent();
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
}
