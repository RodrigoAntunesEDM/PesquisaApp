using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class TituloPesquisaInvalidoException : DomainException
{
    public TituloPesquisaInvalidoException()
        : base("O título da pesquisa é inválido.")
    {
    }
}