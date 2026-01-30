using AutoMapper;
using FluentValidation;
using Nucleo.Visitas.AppService.DTOs;
using Nucleo.Visitas.AppService.Interfaces;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Repositories.Interfaces;

namespace Nucleo.Visitas.AppService.Services;

public class ClienteAppService : IClienteAppService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateClienteDto> _validator;

    public ClienteAppService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<CreateClienteDto> validator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<ClienteDto> CriarAsync(CreateClienteDto dto)
    {
        var resultado = await _validator.ValidateAsync(dto);
        if (!resultado.IsValid)
            throw new ValidationException(resultado.Errors);

        var existente = await _unitOfWork.Clientes.GetByEmailAsync(dto.Email);
        if (existente != null)
            throw new InvalidOperationException("Já existe um cliente com este email.");

        var cliente = _mapper.Map<Cliente>(dto);

        await _unitOfWork.Clientes.CriarAsync(cliente);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<IEnumerable<ClienteDto>> ListarAsync()
    {
        var clientes = await _unitOfWork.Clientes.ListarAsync();
        return _mapper.Map<IEnumerable<ClienteDto>>(clientes);
    }

    public async Task<ClienteDto> GetByIdAsync(int id)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException("Cliente não encontrado");

        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<ClienteDto> AtualizarAsync(int id, UpdateClienteDto dto)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException("Cliente não encontrado");

        var clienteExistente = await _unitOfWork.Clientes.GetByEmailAsync(dto.Email);
        if (clienteExistente != null && clienteExistente.Id != id)
            throw new InvalidOperationException("Já existe um cliente com este email.");

        cliente.Nome = dto.Nome;
        cliente.Email = dto.Email;
        cliente.Telefone = dto.Telefone;

        await _unitOfWork.Clientes.AtualizarAsync(cliente);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task DeletarAsync(int id)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException("Cliente não encontrado");

        await _unitOfWork.Clientes.DeletarAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}
