using PesquisaApp.Domain.Exceptions;
using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.ValueObjects;

public sealed class Resposta : ValueObject
{
    // =========================
    // Backing fields (EF Core)
    // =========================
    private readonly string _chaveRespondente = default!;
    private readonly string _canal = default!;

    private readonly List<RespostaQuestao> _respostas = new();

    // =========================
    // EF Core
    // =========================
    protected Resposta() { }

    // =========================
    // Propriedades
    // =========================
    public string ChaveRespondente => _chaveRespondente;
    public string Canal => _canal;

    public IReadOnlyCollection<RespostaQuestao> RespostasQuestoes =>
        _respostas.AsReadOnly();

    // =========================
    // Construtor
    // =========================
    public Resposta(
        string chaveRespondente,
        string canal,
        IEnumerable<RespostaQuestao> respostas)
    {
        if (string.IsNullOrWhiteSpace(chaveRespondente))
            throw new ValorObrigatorioException(nameof(ChaveRespondente));

        if (string.IsNullOrWhiteSpace(canal))
            throw new ValorObrigatorioException(nameof(Canal));

        if (respostas is null || !respostas.Any())
            throw new ValorInvalidoException(
                "A resposta deve conter ao menos uma questão respondida.");

        _chaveRespondente = chaveRespondente;
        _canal = canal;

        foreach (var resposta in respostas)
            AdicionarRespostaQuestao(resposta);
    }

    // =========================
    // Comportamentos
    // =========================
    internal void AdicionarRespostaQuestao(RespostaQuestao respostaQuestao)
    {
        if (_respostas.Any(r =>
            r.QuestaoTexto.Equals(
                respostaQuestao.QuestaoTexto,
                StringComparison.OrdinalIgnoreCase)))
            throw new QuestaoJaRespondidaException();

        _respostas.Add(respostaQuestao);
    }

    internal void RemoverRespostaQuestao(string questaoTexto)
    {
        var resposta = _respostas.FirstOrDefault(r =>
            r.QuestaoTexto.Equals(
                questaoTexto,
                StringComparison.OrdinalIgnoreCase));

        if (resposta is null)
            throw new RespostaQuestaoNaoEncontradaException();

        _respostas.Remove(resposta);
    }

    // =========================
    // Equality (Value Object)
    // =========================
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return _chaveRespondente;

        foreach (var resposta in _respostas)
            yield return resposta;
    }
}
