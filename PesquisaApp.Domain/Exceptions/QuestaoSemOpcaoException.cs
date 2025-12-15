using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class QuestaoSemOpcaoException : DomainException
{
    public QuestaoSemOpcaoException()
        : base("A questão deve possuir ao menos uma opção.")
    {
    }
}