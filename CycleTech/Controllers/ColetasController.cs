using CycleTechAPI.DTOs;
using CycleTechAPI.Models;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColetasController : ControllerBase
    {
        private readonly ColetaService _coletaService;

        public ColetasController(ColetaService coletaService)
        {
            _coletaService = coletaService;
        }

        /// <summary>
        /// Obtém todas as coletas
        /// </summary>
        [HttpGet]
        public ActionResult<List<ColetaResponseDTO>> GetAll()
        {
            try
            {
                var coletas = _coletaService.GetAll();
                return Ok(coletas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar coletas.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém uma coleta por ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<ColetaResponseDTO> GetById(int id)
        {
            try
            {
                var coleta = _coletaService.GetById(id);
                if (coleta == null)
                {
                    return NotFound(new { message = $"Coleta com ID {id} não encontrada." });
                }
                return Ok(coleta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém coletas por ponto de coleta
        /// </summary>
        [HttpGet("ponto-coleta/{pontoColetaId}")]
        public ActionResult<List<ColetaResponseDTO>> GetByPontoColeta(int pontoColetaId)
        {
            try
            {
                var coletas = _coletaService.GetByPontoColeta(pontoColetaId);
                return Ok(coletas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar coletas por ponto de coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém coletas por operador
        /// </summary>
        [HttpGet("operador/{operadorId}")]
        public ActionResult<List<ColetaResponseDTO>> GetByOperador(int operadorId)
        {
            try
            {
                var coletas = _coletaService.GetByOperador(operadorId);
                return Ok(coletas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar coletas por operador.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém coletas por período
        /// </summary>
        [HttpGet("periodo")]
        public ActionResult<List<ColetaResponseDTO>> GetByDataRange([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
        {
            try
            {
                var coletas = _coletaService.GetByDataRange(dataInicio, dataFim);
                return Ok(coletas);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar coletas por período.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém coletas por material
        /// </summary>
        [HttpGet("material/{materialId}")]
        public ActionResult<List<ColetaResponseDTO>> GetByMaterial(int materialId)
        {
            try
            {
                var coletas = _coletaService.GetByMaterial(materialId);
                return Ok(coletas);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar coletas por material.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém coletas recentes
        /// </summary>
        [HttpGet("recentes")]
        public ActionResult<List<ColetaResponseDTO>> GetColetasRecentes([FromQuery] int quantidade = 10)
        {
            try
            {
                var coletas = _coletaService.GetColetasRecentes(quantidade);
                return Ok(coletas);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar coletas recentes.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cria uma nova coleta
        /// </summary>
        [HttpPost]
        public ActionResult<ColetaResponseDTO> Create([FromBody] ColetaDTO coleta)
        {
            try
            {
                var novaColeta = _coletaService.Create(coleta);
                return CreatedAtAction(nameof(GetById), new { id = novaColeta.Id }, novaColeta);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza uma coleta existente
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<ColetaResponseDTO> Update(int id, [FromBody] ColetaDTO coleta)
        {
            try
            {
                var coletaAtualizada = _coletaService.Update(id, coleta);
                return Ok(coletaAtualizada);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Exclui uma coleta
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _coletaService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar coleta.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém estatísticas de coletas por operador
        /// </summary>
        [HttpGet("operador/{operadorId}/total")]
        public ActionResult<object> GetTotalColetasByOperador(int operadorId)
        {
            try
            {
                var total = _coletaService.GetTotalColetasByOperador(operadorId);
                return Ok(new { operadorId, totalColetas = total });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter total de coletas.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém quantidade total coletada por material
        /// </summary>
        [HttpGet("material/{materialId}/quantidade-total")]
        public ActionResult<object> GetQuantidadeTotalByMaterial(int materialId)
        {
            try
            {
                var quantidade = _coletaService.GetQuantidadeTotalByMaterial(materialId);
                return Ok(new { materialId, quantidadeTotal = quantidade });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao obter quantidade total.", error = ex.Message });
            }
        }
    }
}
