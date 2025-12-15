using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class QuestaoNaoPertencePesquisaException : DomainException
{
    public QuestaoNaoPertencePesquisaException()
        : base("A questão informada não pertence à pesquisa.")
    {
    }
}