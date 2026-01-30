using Microsoft.EntityFrameworkCore;
using Nucleo.Visitas.Domain.Entities;
using Nucleo.Visitas.Domain.Repositories.Interfaces;
using Nucleo.Visitas.Infra.Data;

namespace Nucleo.Visitas.Infra.Repositories;

public class VisitaRepository : IVisitaRepository
{
    private readonly VisitasDbContext _context;

    public VisitaRepository(VisitasDbContext context)
    {
        _context = context;
    }

    public async Task<Visita> GetByIdAsync(int id)
    {
        return await _context.Visitas
            .Include(v => v.Cliente)
            .Include(v => v.Imovel)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<IEnumerable<Visita>> ListarAsync()
    {
        return await _context.Visitas
            .Include(v => v.Cliente)
            .Include(v => v.Imovel)
            .ToListAsync();
    }

    public async Task<IEnumerable<Visita>> ListarPorImovelAsync(int imovelId)
    {
        return await _context.Visitas
            .Include(v => v.Cliente)
            .Include(v => v.Imovel)
            .Where(v => v.ImovelId == imovelId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Visita>> ListarPorClienteAsync(int clienteId)
    {
        return await _context.Visitas
            .Include(v => v.Cliente)
            .Include(v => v.Imovel)
            .Where(v => v.ClienteId == clienteId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Visita>> ListarPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        return await _context.Visitas
            .Include(v => v.Cliente)
            .Include(v => v.Imovel)
            .Where(v => v.DataHora >= dataInicio && v.DataHora <= dataFim)
            .ToListAsync();
    }

    public async Task<bool> VerificarConflitosHorarioAsync(int imovelId, DateTime dataHora)
    {
        return await _context.Visitas
            .AnyAsync(v => v.ImovelId == imovelId && v.DataHora == dataHora);
    }

    public async Task<int> CriarAsync(Visita visita)
    {
        _context.Visitas.Add(visita);
        await _context.SaveChangesAsync();
        return visita.Id;
    }

    public async Task AtualizarAsync(Visita visita)
    {
        _context.Visitas.Update(visita);
        await _context.SaveChangesAsync();
    }
}