using Microsoft.AspNetCore.Mvc;
using CycleTechAPI.Templates.Relatorios;
using CycleTechAPI.Repositories;
using CycleTechAPI.Services;
using CycleTechAPI.Models;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelatoriosController : ControllerBase
    {
        private readonly RelatorioRepository _relatorioRepository;
        private readonly RelatorioService _relatorioService;

        public RelatoriosController(
            RelatorioRepository relatorioRepository,
            RelatorioService relatorioService)
        {
            _relatorioRepository = relatorioRepository;
            _relatorioService = relatorioService;
        }

        /// <summary>
        /// Obtém todos os relatórios
        /// </summary>
        [HttpGet]
        public ActionResult<List<Relatorio>> GetAll()
        {
            try
            {
                var relatorios = _relatorioService.GetAll();
                return Ok(relatorios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar relatórios.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um relatório por ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Relatorio> GetById(int id)
        {
            try
            {
                var relatorio = _relatorioService.GetById(id);
                if (relatorio == null)
                {
                    return NotFound(new { message = $"Relatório com ID {id} não encontrado." });
                }
                return Ok(relatorio);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar relatório.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém relatórios por comunidade
        /// </summary>
        [HttpGet("comunidade/{comunidadeId}")]
        public ActionResult<List<Relatorio>> GetByComunidade(int comunidadeId)
        {
            try
            {
                var relatorios = _relatorioService.GetByComunidade(comunidadeId);
                return Ok(relatorios);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar relatórios por comunidade.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém relatórios por material
        /// </summary>
        [HttpGet("material/{materialId}")]
        public ActionResult<List<Relatorio>> GetByMaterial(int materialId)
        {
            try
            {
                var relatorios = _relatorioService.GetByMaterial(materialId);
                return Ok(relatorios);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar relatórios por material.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém relatórios por ponto de coleta
        /// </summary>
        [HttpGet("ponto-coleta/{pontoColetaId}")]
        public ActionResult<List<Relatorio>> GetByPontoColeta(int pontoColetaId)
        {
            try
            {
                var relatorios = _relatorioService.GetByPontoColeta(pontoColetaId);
                return Ok(relatorios);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar relatórios por ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém relatórios por período
        /// </summary>
        [HttpGet("periodo")]
        public ActionResult<List<Relatorio>> GetByDataRange([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
        {
            try
            {
                var relatorios = _relatorioService.GetByDataRange(dataInicio, dataFim);
                return Ok(relatorios);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar relatórios por período.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém relatórios recentes
        /// </summary>
        [HttpGet("recentes")]
        public ActionResult<List<Relatorio>> GetRecentes([FromQuery] int quantidade = 10)
        {
            try
            {
                var relatorios = _relatorioService.GetRecentes(quantidade);
                return Ok(relatorios);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar relatórios recentes.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cria um novo relatório
        /// </summary>
        [HttpPost]
        public ActionResult<Relatorio> Create([FromBody] Relatorio relatorio)
        {
            try
            {
                var novoRelatorio = _relatorioService.Create(relatorio);
                return CreatedAtAction(nameof(GetById), new { id = novoRelatorio.Id }, novoRelatorio);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar relatório.", error = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza um relatório existente
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<Relatorio> Update(int id, [FromBody] Relatorio relatorio)
        {
            try
            {
                var relatorioAtualizado = _relatorioService.Update(id, relatorio);
                return Ok(relatorioAtualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar relatório.", error = ex.Message });
            }
        }

        /// <summary>
        /// Exclui um relatório
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _relatorioService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar relatório.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém estatísticas gerais dos relatórios
        /// </summary>
        [HttpGet("estatisticas")]
        public ActionResult<object> GetEstatisticas()
        {
            try
            {
                var estatisticas = _relatorioService.GetEstatisticas();
                return Ok(estatisticas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter estatísticas.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém total de relatórios por comunidade
        /// </summary>
        [HttpGet("comunidade/{comunidadeId}/total")]
        public ActionResult<object> GetTotalByComunidade(int comunidadeId)
        {
            try
            {
                var total = _relatorioService.GetTotalByComunidade(comunidadeId);
                return Ok(new { comunidadeId, totalRelatorios = total });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter total de relatórios.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém total de relatórios por ponto de coleta
        /// </summary>
        [HttpGet("ponto-coleta/{pontoColetaId}/total")]
        public ActionResult<object> GetTotalByPontoColeta(int pontoColetaId)
        {
            try
            {
                var total = _relatorioService.GetTotalByPontoColeta(pontoColetaId);
                return Ok(new { pontoColetaId, totalRelatorios = total });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter total de relatórios.", error = ex.Message });
            }
        }

        /// <summary>
        /// Gera relatório em PDF
        /// </summary>
        [HttpGet("pdf")]
        public IActionResult GerarRelatorioPDF([FromQuery] int comunidadeId, [FromQuery] int materialId, [FromQuery] int pontoColetaId)
        {
            var relatorio = new RelatorioPDF(_relatorioRepository);
            relatorio.GerarRelatorio(comunidadeId, materialId, pontoColetaId);

            return File(System.Text.Encoding.UTF8.GetBytes("exemplo"), "text/plain", "relatorio.txt");
        }

        /// <summary>
        /// Gera relatório em Excel
        /// </summary>
        [HttpGet("excel")]
        public IActionResult GerarRelatorioExcel([FromQuery] int comunidadeId, [FromQuery] int materialId, [FromQuery] int pontoColetaId)
        {
            var relatorio = new RelatorioExcel(_relatorioRepository);
            relatorio.GerarRelatorio(comunidadeId, materialId, pontoColetaId);

            return File(System.Text.Encoding.UTF8.GetBytes("exemplo"), "text/csv", "relatorio.csv");
        }
    }
}