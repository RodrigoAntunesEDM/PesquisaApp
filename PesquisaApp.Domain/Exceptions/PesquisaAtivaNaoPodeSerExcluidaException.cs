using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class PesquisaAtivaNaoPodeSerExcluidaException : DomainException
{
    public PesquisaAtivaNaoPodeSerExcluidaException()
        : base("A pesquisa ativa não pode ser excluída.")
    {
    }
}