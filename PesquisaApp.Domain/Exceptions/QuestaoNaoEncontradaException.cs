using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class QuestaoNaoEncontradaException : DomainException
{
    public QuestaoNaoEncontradaException()
        : base("A questão não foi encontrada na pesquisa.")
    {
    }
}