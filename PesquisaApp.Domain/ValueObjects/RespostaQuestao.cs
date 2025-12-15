using PesquisaApp.Domain.Exceptions;
using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.ValueObjects;

public sealed class RespostaQuestao : ValueObject
{
    public string QuestaoTexto { get; private set; } = default!;
    public string OpcaoTexto { get; private set; } = default!;

    // 🔹 Obrigatório para EF Core
    protected RespostaQuestao() { }

    public RespostaQuestao(string questaoTexto, string opcaoTexto)
    {
        if (string.IsNullOrWhiteSpace(questaoTexto))
            throw new ValorObrigatorioException(nameof(QuestaoTexto));

        if (string.IsNullOrWhiteSpace(opcaoTexto))
            throw new ValorObrigatorioException(nameof(OpcaoTexto));

        QuestaoTexto = questaoTexto;
        OpcaoTexto = opcaoTexto;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return QuestaoTexto;
        yield return OpcaoTexto;
    }
}