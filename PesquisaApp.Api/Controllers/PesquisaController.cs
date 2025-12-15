using Microsoft.AspNetCore.Mvc;
using PesquisaApp.Api.Dtos;
using PesquisaApp.Domain.Entities;
using PesquisaApp.Domain.Exceptions;
using PesquisaApp.Domain.Repositories;
using PesquisaApp.Domain.Shared;
using PesquisaApp.Domain.ValueObjects;
using static PesquisaApp.Api.Dtos.RespostaQuestaoDto;

namespace PesquisaApp.Api.Controllers
{
    [ApiController]
    [Route("api/pesquisas")]
    public class PesquisaController : ControllerBase
    {
        private readonly IPesquisaRepository _pesquisaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PesquisaController(IPesquisaRepository pesquisaRepository, IUnitOfWork unitOfWork)
        {
            _pesquisaRepository = pesquisaRepository;
            _unitOfWork = unitOfWork;
        }


        // =========================
        // Criar Pesquisa
        // =========================
        [HttpPost]
        public async Task<ActionResult<PesquisaDto.PesquisaResponse>> Criar([FromBody] PesquisaDto.PesquisaRequest request)
        {
            var pesquisa = Pesquisa.Criar(request.Titulo); // Usa o método estático Criar

            await _pesquisaRepository.AdicionarAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return Ok(new PesquisaDto.PesquisaResponse
            {
                Id = pesquisa.Id,
                Titulo = pesquisa.Titulo,
                DataCriacao = pesquisa.DataCriacao,
                DataAlteracao = pesquisa.DataAlteracao,
                Ativa = pesquisa.Ativa
            });
        }

        // =========================
        // Atualizar Título
        // =========================
        [HttpPut("{id}/titulo")]
        public async Task<ActionResult<PesquisaDto.PesquisaResponse>> AtualizarTitulo(
            Guid id,
            [FromBody] PesquisaDto.PesquisaRequest request)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            pesquisa.AtualizarTitulo(request.Titulo);
            await _pesquisaRepository.AtualizarAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return Ok(new PesquisaDto.PesquisaResponse
            {
                Id = pesquisa.Id,
                Titulo = pesquisa.Titulo,
                DataAlteracao = pesquisa.DataAlteracao
            });
        }

        // =========================
        // Consultar Pesquisa
        // =========================

        // GET: api/pesquisa
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PesquisaDto.PesquisaResponse>>> ObterTodas()
        {
            var pesquisas = await _pesquisaRepository.ObterTodasAsync();

            var response = pesquisas.Select(p => new PesquisaDto.PesquisaResponse
            {
                Id = p.Id,
                Titulo = p.Titulo,
                DataCriacao = p.DataCriacao,
                DataAlteracao = p.DataAlteracao,
                Ativa = p.Ativa
            });

            return Ok(response);
        }

        // GET: api/pesquisa/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PesquisaDto.PesquisaResponse>> ObterPorId(Guid id)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa == null) return NotFound();

            var response = new PesquisaDto.PesquisaResponse
            {
                Id = pesquisa.Id,
                Titulo = pesquisa.Titulo,
                DataCriacao = pesquisa.DataCriacao,
                DataAlteracao = pesquisa.DataAlteracao,
                Ativa = pesquisa.Ativa
            };

            return Ok(response);
        }

        // =========================
        // Inativar Pesquisa
        // =========================
        [HttpPost("{id}/inativar")]
        public async Task<ActionResult<PesquisaDto.PesquisaResponse>> Inativar(Guid id)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            pesquisa.Inativar();
            await _pesquisaRepository.AtualizarAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return Ok(new PesquisaDto.PesquisaResponse
            {
                Id = pesquisa.Id,
                Titulo = pesquisa.Titulo,
                DataCriacao = pesquisa.DataCriacao,
                DataAlteracao = pesquisa.DataAlteracao,
                Ativa = pesquisa.Ativa
            });
        }

        // =========================
        // Reativar Pesquisa
        // =========================
        [HttpPost("{id}/reativar")]
        public async Task<ActionResult<PesquisaDto.PesquisaResponse>> Reativar(Guid id)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            pesquisa.Reativar();
            await _pesquisaRepository.AtualizarAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return Ok(new PesquisaDto.PesquisaResponse
            {
                Id = pesquisa.Id,
                Titulo = pesquisa.Titulo,
                DataCriacao = pesquisa.DataCriacao,
                DataAlteracao = pesquisa.DataAlteracao,
                Ativa = pesquisa.Ativa
            });
        }

        // =========================
        // Excluir Pesquisa
        // =========================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(Guid id)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            pesquisa.Excluir();
            await _pesquisaRepository.RemoverAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return NoContent();
        }



        // =========================
        // Adicionar Questão
        // =========================
        [HttpPost("{id}/questoes")]
        public async Task<ActionResult<QuestaoDto.QuestaoResponse>> AdicionarQuestao(
            Guid id,
            [FromBody] QuestaoDto.QuestaoRequest request)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            var questao = new Questao(request.Texto, request.Opcoes.Select(o => new Opcao(o)));
            pesquisa.AdicionarQuestao(questao);
            await _pesquisaRepository.AtualizarAsync(pesquisa);
            await _unitOfWork.CommitAsync();


            return Ok(new QuestaoDto.QuestaoResponse
            {
                Texto = questao.Texto,
                Opcoes = questao.Opcoes.Select(o => o.Texto).ToList()
            });
        }


        // =========================
        // GET: Obter todas as questões de uma pesquisa
        // =========================
        [HttpGet("{id}/questoes")]
        public async Task<ActionResult<IEnumerable<QuestaoDto.QuestaoResponse>>> ObterQuestoes(Guid id)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            var response = pesquisa.Questoes.Select(q => new QuestaoDto.QuestaoResponse
            {
                Texto = q.Texto,
                Opcoes = q.Opcoes.Select(o => o.Texto).ToList()
            });

            return Ok(response);
        }


        // =========================
        // Remover Questão
        // =========================
        [HttpDelete("{id}/questoes")]
        public async Task<IActionResult> RemoverQuestao(
            Guid id,
            [FromBody] QuestaoDto.QuestaoRequest request)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            var questao = pesquisa.Questoes.FirstOrDefault(q => q.Texto == request.Texto);
            if (questao is null) return NotFound();

            pesquisa.RemoverQuestao(questao);
            await _pesquisaRepository.AtualizarAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return NoContent();
        }




        // =========================
        // Responder Pesquisa
        // =========================
        [HttpPost("{id}/responder")]
        public async Task<ActionResult> ResponderPesquisa(
            Guid id,
            [FromBody] RespostaDto.RespostaRequest request)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            var resposta = new Resposta(
                request.ChaveRespondente,
                request.Canal,
                request.RespostasQuestoes.Select(rq =>
                    new RespostaQuestao(rq.QuestaoTexto, rq.OpcaoTexto))
            );

            pesquisa.ResponderPesquisa(resposta);

            await _pesquisaRepository.AtualizarAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return Ok();
        }


        // =========================
        // GET: Obter todas as respostas de uma pesquisa
        // =========================
        [HttpGet("{id}/respostas")]
        public async Task<ActionResult<IEnumerable<RespostaDto.RespostaResponse>>> ObterRespostas(Guid id)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            var response = pesquisa.Respostas.Select(r => new RespostaDto.RespostaResponse
            {
                Canal = r.Canal,
                ChaveRespondente = r.ChaveRespondente,
                RespostasQuestoes = r.RespostasQuestoes.Select(rq => new RespostaQuestaoDto.RespostaQuestaoResponse
                {
                    QuestaoTexto = rq.QuestaoTexto,
                    OpcaoTexto = rq.OpcaoTexto
                }).ToList()
            });

            return Ok(response);
        }

        // =========================
        // Remover Resposta de Questão específica
        // =========================
        [HttpDelete("{id}/respostas/questoes")]
        public async Task<IActionResult> RemoverRespostaQuestao(
            Guid id,
            [FromBody] RemoverRespostaQuestao request)
        {
            var pesquisa = await _pesquisaRepository.ObterPorIdAsync(id);
            if (pesquisa is null) return NotFound();

            pesquisa.RemoverRespostaQuestao(
                request.ChaveRespondente,
                request.QuestaoTexto
            );

            await _pesquisaRepository.AtualizarAsync(pesquisa);
            await _unitOfWork.CommitAsync();

            return NoContent();
        }



    }
}
