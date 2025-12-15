using PesquisaApp.Domain.Shared;

namespace PesquisaApp.Domain.Exceptions;

public sealed class RespostaQuestaoNaoEncontradaException : DomainException
{
    public RespostaQuestaoNaoEncontradaException()
        : base("Resposta da questão não encontrada.")
    {
    }
}