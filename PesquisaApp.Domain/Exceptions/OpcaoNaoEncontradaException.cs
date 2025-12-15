using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class OpcaoNaoEncontradaException : DomainException
{
    public OpcaoNaoEncontradaException()
        : base("A opção não foi encontrada na questão.")
    {
    }
}