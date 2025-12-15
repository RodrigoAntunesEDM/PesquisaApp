using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class QuestaoDuplicadaException : DomainException
{
    public QuestaoDuplicadaException()
        : base("A questão já existe na pesquisa.")
    {
    }
}