using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class RespostaNaoEncontradaException : DomainException
{
    public RespostaNaoEncontradaException()
        : base("A resposta não foi encontrada.")
    {
    }
}