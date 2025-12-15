using Microsoft.EntityFrameworkCore;
using PesquisaApp.Domain.Entities;
using PesquisaApp.Domain.Repositories;
using PesquisaApp.Infrastructure.Persistence;

namespace PesquisaApp.Infrastructure.Repositories;

public sealed class PesquisaRepository : IPesquisaRepository
{
    private readonly PesquisaDbContext _context;

    public PesquisaRepository(PesquisaDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Pesquisa pesquisa)
    {
        await _context.Pesquisas.AddAsync(pesquisa);
    }

    public Task AtualizarAsync(Pesquisa pesquisa)
    {
        _context.Pesquisas.Update(pesquisa);
        return Task.CompletedTask;
    }

    public Task RemoverAsync(Pesquisa pesquisa)
    {
        _context.Pesquisas.Remove(pesquisa);
        return Task.CompletedTask;
    }

    public async Task<Pesquisa?> ObterPorIdAsync(Guid id)
    {
        return await _context.Pesquisas
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyCollection<Pesquisa>> ObterTodasAsync()
    {
        return await _context.Pesquisas
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> ExisteAsync(Guid id)
    {
        return await _context.Pesquisas.AnyAsync(p => p.Id == id);
    }
}