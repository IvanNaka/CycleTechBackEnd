using CycleTechAPI.Models;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PontosColetaController : ControllerBase
    {
        private readonly PontoColetaService _pontoColetaService;

        public PontosColetaController(PontoColetaService pontoColetaService)
        {
            _pontoColetaService = pontoColetaService;
        }

        /// <summary>
        /// Obtém todos os pontos de coleta
        /// </summary>
        [HttpGet]
        public ActionResult<List<PontoColeta>> GetAll()
        {
            try
            {
                var pontosColeta = _pontoColetaService.GetAll();
                return Ok(pontosColeta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar pontos de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém pontos de coleta ativos
        /// </summary>
        [HttpGet("ativos")]
        public ActionResult<List<PontoColeta>> GetAtivos()
        {
            try
            {
                var pontosColeta = _pontoColetaService.GetAtivos();
                return Ok(pontosColeta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar pontos ativos.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém pontos de coleta inativos
        /// </summary>
        [HttpGet("inativos")]
        public ActionResult<List<PontoColeta>> GetInativos()
        {
            try
            {
                var pontosColeta = _pontoColetaService.GetInativos();
                return Ok(pontosColeta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar pontos inativos.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um ponto de coleta por ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<PontoColeta> GetById(int id)
        {
            try
            {
                var pontoColeta = _pontoColetaService.GetById(id);
                if (pontoColeta == null)
                {
                    return NotFound(new { message = $"Ponto de coleta com ID {id} não encontrado." });
                }
                return Ok(pontoColeta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém ponto de coleta por nome
        /// </summary>
        [HttpGet("nome/{nome}")]
        public ActionResult<PontoColeta> GetByNome(string nome)
        {
            try
            {
                var pontoColeta = _pontoColetaService.GetByNome(nome);
                if (pontoColeta == null)
                {
                    return NotFound(new { message = $"Ponto de coleta com nome '{nome}' não encontrado." });
                }
                return Ok(pontoColeta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém pontos de coleta por administrador
        /// </summary>
        [HttpGet("administrador/{administradorId}")]
        public ActionResult<List<PontoColeta>> GetByAdministrador(int administradorId)
        {
            try
            {
                var pontosColeta = _pontoColetaService.GetByAdministrador(administradorId);
                return Ok(pontosColeta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar pontos por administrador.", error = ex.Message });
            }
        }

        /// <summary>
        /// Pesquisa pontos de coleta
        /// </summary>
        [HttpGet("search/{termo}")]
        public ActionResult<List<PontoColeta>> Search(string termo)
        {
            try
            {
                var pontosColeta = _pontoColetaService.Search(termo);
                return Ok(pontosColeta);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao pesquisar pontos de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cria um novo ponto de coleta
        /// </summary>
        [HttpPost]
        public ActionResult<PontoColeta> Create([FromBody] PontoColeta pontoColeta)
        {
            try
            {
                var novoPontoColeta = _pontoColetaService.Create(pontoColeta);
                return CreatedAtAction(nameof(GetById), new { id = novoPontoColeta.Id }, novoPontoColeta);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza um ponto de coleta existente
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<PontoColeta> Update(int id, [FromBody] PontoColeta pontoColeta)
        {
            try
            {
                var pontoColetaAtualizado = _pontoColetaService.Update(id, pontoColeta);
                return Ok(pontoColetaAtualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Exclui um ponto de coleta
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _pontoColetaService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Ativa um ponto de coleta
        /// </summary>
        [HttpPatch("{id}/ativar")]
        public ActionResult Ativar(int id)
        {
            try
            {
                _pontoColetaService.Ativar(id);
                return Ok(new { message = "Ponto de coleta ativado com sucesso." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao ativar ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Desativa um ponto de coleta
        /// </summary>
        [HttpPatch("{id}/desativar")]
        public ActionResult Desativar(int id)
        {
            try
            {
                _pontoColetaService.Desativar(id);
                return Ok(new { message = "Ponto de coleta desativado com sucesso." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao desativar ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém estatísticas dos pontos de coleta
        /// </summary>
        [HttpGet("estatisticas")]
        public ActionResult<object> GetEstatisticas()
        {
            try
            {
                var estatisticas = _pontoColetaService.GetEstatisticas();
                return Ok(estatisticas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter estatísticas.", error = ex.Message });
            }
        }
    }
}
