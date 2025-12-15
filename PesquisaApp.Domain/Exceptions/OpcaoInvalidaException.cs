using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class OpcaoInvalidaException : DomainException
{
    public OpcaoInvalidaException()
        : base("A opção selecionada não pertence à questão.")
    {
    }
}