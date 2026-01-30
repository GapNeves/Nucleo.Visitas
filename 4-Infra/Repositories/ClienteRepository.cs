using Microsoft.EntityFrameworkCore;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Repositories.Interfaces;
using Nucleo.Visitas.Infra.Data;

namespace Nucleo.Visitas.Infra.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly VisitasDbContext _context;
    
    public ClienteRepository(VisitasDbContext context)
    {
        _context = context;
    }

    public async Task<Cliente> GetByIdAsync(int id)
    {
        return await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cliente> GetByEmailAsync(string email)
    {
        return await _context.Clientes.FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<IEnumerable<Cliente>> ListarAsync()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<int> CriarAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente.Id;
    }

    public async Task AtualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task DeletarAsync(int id)
    {
        var cliente = await GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException("Cliente não encontrado");

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }

}
