using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class OpcaoJaRespondidaException : DomainException
{
    public OpcaoJaRespondidaException()
        : base("A opção já foi respondida e não pode ser removida.")
    {
    }
}