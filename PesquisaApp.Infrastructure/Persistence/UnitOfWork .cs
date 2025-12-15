using PesquisaApp.Domain.Shared;
using PesquisaApp.Infrastructure.Persistence;

namespace PesquisaApp.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly PesquisaDbContext _context;

    public UnitOfWork(PesquisaDbContext context)
    {
        _context = context;
    }

    public Task<int> CommitAsync()
    {
        return _context.SaveChangesAsync();
    }
}