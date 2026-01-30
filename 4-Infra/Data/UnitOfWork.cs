using Nucleo.Visitas.Domain.Repositories.Interfaces;
using Nucleo.Visitas.Infra.Repositories;

namespace Nucleo.Visitas.Infra.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly VisitasDbContext _context;
    private IClienteRepository _clienteRepository;
    private IImovelRepository _imovelRepository;
    private IVisitaRepository _visitaRepository;

    public UnitOfWork(VisitasDbContext context)
    {
        _context = context;
    }

    public IClienteRepository Clientes => 
        _clienteRepository ??= new ClienteRepository(_context);

    public IImovelRepository Imoveis =>
        _imovelRepository ??= new ImovelRepository(_context);

    public IVisitaRepository Visitas => _visitaRepository ??= new VisitaRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}
