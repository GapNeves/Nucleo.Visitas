using AutoMapper;
using FluentValidation;
using Nucleo.Visitas.AppService.DTOs;
using Nucleo.Visitas.AppService.Interfaces;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Repositories.Interfaces;

namespace Nucleo.Visitas.AppService.Services;

public class ImovelAppService : IImovelAppService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateImovelDto> _validator;

    public ImovelAppService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<CreateImovelDto> validator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<ImovelDto> CriarAsync(CreateImovelDto dto)
    {
        var resultado = await _validator.ValidateAsync(dto);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var imovel = _mapper.Map<Imovel>(dto);

        await _unitOfWork.Imoveis.CriarAsync(imovel);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ImovelDto>(imovel);
    }

    public async Task<IEnumerable<ImovelDto>> ListarAsync()
    {
        var imoveis = await _unitOfWork.Imoveis.ListarAsync();
        return _mapper.Map<IEnumerable<ImovelDto>>(imoveis);
    }

    public async Task<ImovelDto> GetByIdAsync(int id)
    {
        var imovel = await _unitOfWork.Imoveis.GetByIdAsync(id);
        if (imovel == null)
            throw new KeyNotFoundException("Imóvel não encontrado");

        return _mapper.Map<ImovelDto>(imovel);
    }

    public async Task AtualizarAsync(int id, UpdateImovelDto dto)
    {
        var imovel = await _unitOfWork.Imoveis.GetByIdAsync(id);
        if (imovel == null)
            throw new KeyNotFoundException("Imóvel não encontrado");

        imovel.Titulo = dto.Titulo;
        imovel.Endereco = dto.Endereco;
        imovel.Cidade = dto.Cidade;
        imovel.Preco = dto.Preco;
        imovel.Status = (Nucleo.Visitas.Domain.Enums.Status.StatusImovel)dto.Status;

        await _unitOfWork.Imoveis.AtualizarAsync(imovel);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeletarAsync(int id)
    {
        var imovel = await _unitOfWork.Imoveis.GetByIdAsync(id);
        if (imovel == null)
            throw new KeyNotFoundException("Imóvel não encontrado");

        await _unitOfWork.Imoveis.DeletarAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}
