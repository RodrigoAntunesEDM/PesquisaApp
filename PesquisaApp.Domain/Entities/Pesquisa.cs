using PesquisaApp.Domain.Exceptions;
using PesquisaApp.Domain.Shared;
using PesquisaApp.Domain.ValueObjects;
using System.Xml.Linq;

namespace PesquisaApp.Domain.Entities;

public class Pesquisa : EntidadeBase
{
    public string Titulo { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime DataAlteracao { get; private set; }
    public bool Ativa { get; private set; }

    private readonly List<Questao> _questoes = new();
    public IReadOnlyCollection<Questao> Questoes => _questoes.AsReadOnly();

    private readonly List<Resposta> _respostas = new();
    public IReadOnlyCollection<Resposta> Respostas => _respostas.AsReadOnly();

    // EF Core
    protected Pesquisa() { }

    private Pesquisa(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new TituloPesquisaInvalidoException();

        Titulo = titulo;
        DataCriacao = DateTime.UtcNow;
        DataAlteracao = DataCriacao;
        Ativa = true;
    }

    public static Pesquisa Criar(string titulo)
    {
        return new Pesquisa(titulo);
    }

    public void AtualizarTitulo(string newTitulo)
    {
        if (string.IsNullOrWhiteSpace(newTitulo))
            throw new TituloPesquisaInvalidoException();

        Titulo = newTitulo;
        DataAlteracao = DateTime.UtcNow;
    }

    // =========================
    // QUESTÕES
    // =========================

    public void AdicionarQuestao(Questao questao)
    {
        ValidarPesquisaAtiva();

        if (_questoes.Contains(questao))
            throw new QuestaoDuplicadaException();

        _questoes.Add(questao);
        AtualizarDataAlteracao();
    }

    public void RemoverQuestao(Questao questao)
    {
        ValidarPesquisaAtiva();

        if (!_questoes.Contains(questao))
            throw new QuestaoNaoEncontradaException();

        if (_respostas.Any(r =>
            r.RespostasQuestoes.Any(rq =>
                rq.QuestaoTexto.Equals(questao.Texto, StringComparison.OrdinalIgnoreCase))))
            throw new QuestaoJaRespondidaException();

        _questoes.Remove(questao);
        AtualizarDataAlteracao();
    }

    // =========================
    // OPÇÕES
    // =========================

    public void AdicionarOpcaoQuestao(Questao questao, Opcao opcao)
    {
        ValidarPesquisaAtiva();

        var questaoExistente = ObterQuestao(questao);

        if (questaoExistente.Opcoes.Contains(opcao))
            throw new OpcaoDuplicadaException();

        var novaQuestao = new Questao(
            questaoExistente.Texto,
            questaoExistente.Opcoes.Append(opcao)
        );

        SubstituirQuestao(questaoExistente, novaQuestao);
    }

    public void RemoverOpcaoQuestao(Questao questao, Opcao opcao)
    {
        ValidarPesquisaAtiva();

        var questaoExistente = ObterQuestao(questao);

        if (!questaoExistente.Opcoes.Contains(opcao))
            throw new OpcaoNaoEncontradaException();

        if (_respostas.Any(r =>
            r.RespostasQuestoes.Any(rq =>
                rq.QuestaoTexto.Equals(questaoExistente.Texto, StringComparison.OrdinalIgnoreCase) &&
                rq.OpcaoTexto.Equals(opcao.Texto, StringComparison.OrdinalIgnoreCase))))
            throw new OpcaoJaRespondidaException();

        if (questaoExistente.Opcoes.Count == 1)
            throw new QuestaoSemOpcaoException();

        var novaQuestao = new Questao(
            questaoExistente.Texto,
            questaoExistente.Opcoes.Where(o => !o.Equals(opcao))
        );

        SubstituirQuestao(questaoExistente, novaQuestao);
    }

    // =========================
    // RESPOSTAS
    // =========================

    public void ResponderPesquisa(Resposta resposta)
    {
        if (!Ativa)
            throw new PesquisaInativaException();

        foreach (var respostaQuestao in resposta.RespostasQuestoes)
        {
            var questao = _questoes.FirstOrDefault(q =>
                q.Texto.Equals(respostaQuestao.QuestaoTexto, StringComparison.OrdinalIgnoreCase));

            if (questao is null)
                throw new QuestaoNaoPertencePesquisaException();

            if (!questao.Opcoes.Any(o =>
                o.Texto.Equals(respostaQuestao.OpcaoTexto, StringComparison.OrdinalIgnoreCase)))
                throw new OpcaoInvalidaException();
        }

        _respostas.Add(resposta);
        AtualizarDataAlteracao();
    }

    public void RemoverRespostaQuestao(string chaveRespondente, string questaoTexto)
    {
        var resposta = _respostas.FirstOrDefault(r =>
            r.ChaveRespondente.Equals(chaveRespondente, StringComparison.OrdinalIgnoreCase));

        if (resposta is null)
            throw new RespostaNaoEncontradaException();

        resposta.RemoverRespostaQuestao(questaoTexto);

        // Regra de negócio:
        // se não sobrar nenhuma questão, remove a resposta inteira
        if (!resposta.RespostasQuestoes.Any())
            _respostas.Remove(resposta);

        AtualizarDataAlteracao();
    }
    
    /*
    public void RemoverRespostaPesquisa(Resposta resposta)
    {
        if (!_respostas.Contains(resposta))
            throw new RespostaNaoEncontradaException();

        _respostas.Remove(resposta);
        AtualizarDataAlteracao();
    }
    */

    // =========================
    // CICLO DE VIDA
    // =========================

    public void Inativar()
    {
        if (!Ativa)
            return;

        Ativa = false;
        AtualizarDataAlteracao();
    }

    public void Reativar()
    {
        if (Ativa)
            return;

        Ativa = true;
        AtualizarDataAlteracao();
    }

    public void Excluir()
    {
        if (Ativa)
            throw new PesquisaAtivaNaoPodeSerExcluidaException();
    }

    // =========================
    // AUXILIARES
    // =========================

    private void ValidarPesquisaAtiva()
    {
        if (!Ativa)
            throw new PesquisaInativaException();
    }

    private Questao ObterQuestao(Questao questao)
    {
        var existente = _questoes.FirstOrDefault(q => q.Equals(questao));
        if (existente is null)
            throw new QuestaoNaoEncontradaException();

        return existente;
    }

    private void SubstituirQuestao(Questao antiga, Questao nova)
    {
        _questoes.Remove(antiga);
        _questoes.Add(nova);
        AtualizarDataAlteracao();
    }

    private void AtualizarDataAlteracao()
    {
        DataAlteracao = DateTime.UtcNow;
    }
}