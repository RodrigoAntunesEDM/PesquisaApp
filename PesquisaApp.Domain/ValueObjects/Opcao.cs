using PesquisaApp.Domain.Exceptions;
using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.ValueObjects;

public sealed class Opcao : ValueObject
{
    public string Texto { get; private set; }

    public Opcao(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ValorObrigatorioException(nameof(Texto));

        Texto = texto;
    }

    // 🔹 EF Core
    private Opcao()
    {
        Texto = string.Empty;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Texto;
    }
}