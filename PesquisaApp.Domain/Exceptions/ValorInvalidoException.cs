using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class ValorInvalidoException : DomainException
{
    public ValorInvalidoException(string mensagem)
        : base(mensagem)
    {
    }
}