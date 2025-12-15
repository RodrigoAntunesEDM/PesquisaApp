using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class PesquisaInativaException : DomainException
{
    public PesquisaInativaException()
        : base("A pesquisa está inativa.")
    {
    }
}