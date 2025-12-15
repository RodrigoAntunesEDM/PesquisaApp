using PesquisaApp.Domain.Entities;

namespace PesquisaApp.Domain.Repositories;

public interface IPesquisaRepository
{
    Task AdicionarAsync(Pesquisa pesquisa);
    Task AtualizarAsync(Pesquisa pesquisa);
    Task RemoverAsync(Pesquisa pesquisa);

    Task<Pesquisa?> ObterPorIdAsync(Guid id);
    Task<IReadOnlyCollection<Pesquisa>> ObterTodasAsync();

    Task<bool> ExisteAsync(Guid id);
}
