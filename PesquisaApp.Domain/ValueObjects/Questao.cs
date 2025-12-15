using PesquisaApp.Domain.Exceptions;
using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.ValueObjects;

public sealed class Questao : ValueObject
{
    private readonly List<Opcao> _opcoes = new();

    public string Texto { get; }
    public IReadOnlyCollection<Opcao> Opcoes => _opcoes.AsReadOnly();

    // 🔹 OBRIGATÓRIO para EF Core
    protected Questao() { }

    public Questao(string texto, IEnumerable<Opcao> opcoes)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ValorObrigatorioException(nameof(Texto));

        if (opcoes is null || !opcoes.Any())
            throw new QuestaoSemOpcaoException();

        Texto = texto;

        foreach (var opcao in opcoes)
            AdicionarOpcao(opcao);
    }

    internal void AdicionarOpcao(Opcao opcao)
    {
        if (_opcoes.Any(o => o.Equals(opcao)))
            throw new OpcaoDuplicadaException();

        _opcoes.Add(opcao);
    }

    internal void RemoverOpcao(Opcao opcao)
    {
        if (!_opcoes.Remove(opcao))
            throw new OpcaoNaoEncontradaException();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Texto;
    }
}