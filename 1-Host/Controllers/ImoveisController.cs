using Microsoft.AspNetCore.Mvc;
using Nucleo.Visitas.AppService.DTOs;
using Nucleo.Visitas.AppService.Interfaces;

namespace Nucleo.Visitas.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImoveisController : ControllerBase
{
    private readonly IImovelAppService _service;

    public ImoveisController(IImovelAppService service)
    {
        _service = service;
    }
    
    /// <summary>
    /// Cria um novo imóvel
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ImovelDto>> Criar([FromBody] CreateImovelDto dto)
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
    /// Lista todos os imóveis
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ImovelDto>>> Listar()
    {
        var resultado = await _service.ListarAsync();
        return Ok(resultado);
    }

    /// <summary>
    /// Obtém um imóvel por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ImovelDto>> GetById(int id)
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
    /// Atualiza um imóvel existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] UpdateImovelDto dto)
    {
        try
        {
            await _service.AtualizarAsync(id, dto);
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

    /// <summary>
    /// Remove um imóvel por ID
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
