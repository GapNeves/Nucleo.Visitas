using Microsoft.EntityFrameworkCore;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Repositories.Interfaces;
using Nucleo.Visitas.Infra.Data;

namespace Nucleo.Visitas.Infra.Repositories;

public class ImovelRepository : IImovelRepository
{
    private readonly VisitasDbContext _context;

    public ImovelRepository(VisitasDbContext context)
    {
        _context = context;
    }

    public async Task<Imovel> GetByIdAsync(int id)
    {
        return await _context.Imoveis.FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<IEnumerable<Imovel>> ListarAsync()
    {
        return await _context.Imoveis.ToListAsync();
    }

    public async Task<int> CriarAsync(Imovel imovel)
    {
        _context.Imoveis.Add(imovel);
        await _context.SaveChangesAsync();
        return imovel.Id;
    }

    public async Task AtualizarAsync(Imovel imovel)
    {
        _context.Imoveis.Update(imovel);
        await _context.SaveChangesAsync();
    }

    public async Task DeletarAsync(int id)
    {
        var imovel = await GetByIdAsync(id);
        if (imovel == null)
            throw new KeyNotFoundException("Imóvel não encontrado");

        _context.Imoveis.Remove(imovel);
        await _context.SaveChangesAsync();
    }
}
