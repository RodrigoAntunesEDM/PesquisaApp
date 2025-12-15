using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class ValorObrigatorioException : DomainException
{
    public ValorObrigatorioException(string nomeCampo)
        : base($"O campo '{nomeCampo}' é obrigatório.")
    {
    }
}