using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class QuestaoJaRespondidaException : DomainException
{
    public QuestaoJaRespondidaException()
        : base("A questão já possui respostas e não pode ser alterada.")
    {
    }
}