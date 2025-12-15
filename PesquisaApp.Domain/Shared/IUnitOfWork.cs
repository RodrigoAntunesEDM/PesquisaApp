namespace PesquisaApp.Domain.Shared;

public interface IUnitOfWork
{
    Task<int> CommitAsync();
}