using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class OpcaoDuplicadaException : DomainException
{
    public OpcaoDuplicadaException()
        : base("A opção já existe para esta questão.")
    {
    }
}