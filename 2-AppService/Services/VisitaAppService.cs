using AutoMapper;
using FluentValidation;
using Nucleo.Visitas.AppService.DTOs;
using Nucleo.Visitas.AppService.Interfaces;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Repositories.Interfaces;

namespace Nucleo.Visitas.AppService.Services;

public class VisitaAppService : IVisitaAppService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateVisitaDto> _validator;

    public VisitaAppService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<CreateVisitaDto> validator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<VisitaDto> CriarAsync(CreateVisitaDto dto)
    {
        var resultado = await _validator.ValidateAsync(dto);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        // Verificar se cliente existe
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(dto.ClienteId);
        if (cliente == null)
            throw new InvalidOperationException("Cliente não encontrado");

        // Verificar se imóvel existe e está ativo
        var imovel = await _unitOfWork.Imoveis.GetByIdAsync(dto.ImovelId);
        if (imovel == null)
            throw new InvalidOperationException("Imóvel não encontrado");

        if (!imovel.PodeAgendarVisita())
            throw new InvalidOperationException("Imóvel inativo não pode receber novas visitas");

        // Verificar conflitos de horário
        var temConflito = await _unitOfWork.Visitas.VerificarConflitosHorarioAsync(dto.ImovelId, dto.DataHora);
        if (temConflito)
            throw new InvalidOperationException("Já existe uma visita agendada para este imóvel neste horário");

        var visita = _mapper.Map<Visita>(dto);

        await _unitOfWork.Visitas.CriarAsync(visita);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<VisitaDto>(visita);
    }

    public async Task<IEnumerable<VisitaDto>> ListarAsync(int? imovelId = null, int? clienteId = null, DateTime? dataInicio = null, DateTime? dataFim = null)
    {
        IEnumerable<Visita> visitas;

        if (imovelId.HasValue)
            visitas = await _unitOfWork.Visitas.ListarPorImovelAsync(imovelId.Value);
        else if (clienteId.HasValue)
            visitas = await _unitOfWork.Visitas.ListarPorClienteAsync(clienteId.Value);
        else if (dataInicio.HasValue && dataFim.HasValue)
            visitas = await _unitOfWork.Visitas.ListarPorPeriodoAsync(dataInicio.Value, dataFim.Value);
        else
            visitas = await _unitOfWork.Visitas.ListarAsync();

        return _mapper.Map<IEnumerable<VisitaDto>>(visitas);
    }

    public async Task<VisitaDto> GetByIdAsync(int id)
    {
        var visita = await _unitOfWork.Visitas.GetByIdAsync(id);
        if (visita == null)
            throw new KeyNotFoundException("Visita não encontrada");

        return _mapper.Map<VisitaDto>(visita);
    }

    public async Task MarcarRealizadaAsync(int id, string? feedback, bool foiAlugado)
    {
        var visita = await _unitOfWork.Visitas.GetByIdAsync(id);
        if (visita == null)
            throw new KeyNotFoundException("Visita não encontrada");

        visita.Marcar(feedback, foiAlugado);

        await _unitOfWork.Visitas.AtualizarAsync(visita);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelarAsync(int id, string motivo)
    {
        var visita = await _unitOfWork.Visitas.GetByIdAsync(id);
        if (visita == null)
            throw new KeyNotFoundException("Visita não encontrada");

        visita.Cancelar(motivo);

        await _unitOfWork.Visitas.AtualizarAsync(visita);
        await _unitOfWork.SaveChangesAsync();
    }
}
