using CycleTechAPI.Models;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperadoresController : ControllerBase
    {
        private readonly OperadorService _operadorService;

        public OperadoresController(OperadorService operadorService)
        {
            _operadorService = operadorService;
        }

        /// <summary>
        /// Obtém todos os operadores
        /// </summary>
        [HttpGet]
        public ActionResult<List<Operador>> GetAll()
        {
            try
            {
                var operadores = _operadorService.GetAll();
                return Ok(operadores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar operadores.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um operador por ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Operador> GetById(int id)
        {
            try
            {
                var operador = _operadorService.GetById(id);
                if (operador == null)
                {
                    return NotFound(new { message = $"Operador com ID {id} não encontrado." });
                }
                return Ok(operador);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar operador.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um operador por ID do usuário
        /// </summary>
        [HttpGet("usuario/{usuarioId}")]
        public ActionResult<Operador> GetByUsuarioId(int usuarioId)
        {
            try
            {
                var operador = _operadorService.GetByUsuarioId(usuarioId);
                if (operador == null)
                {
                    return NotFound(new { message = $"Operador para o usuário ID {usuarioId} não encontrado." });
                }
                return Ok(operador);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar operador.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém operadores por empresa
        /// </summary>
        [HttpGet("empresa/{empresa}")]
        public ActionResult<List<Operador>> GetByEmpresa(string empresa)
        {
            try
            {
                var operadores = _operadorService.GetByEmpresa(empresa);
                return Ok(operadores);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar operadores por empresa.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cria um novo operador
        /// </summary>
        [HttpPost]
        public ActionResult<Operador> Create([FromBody] Operador operador)
        {
            try
            {
                var novoOperador = _operadorService.Create(operador);
                return CreatedAtAction(nameof(GetById), new { id = novoOperador.Id }, novoOperador);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar operador.", error = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza um operador existente
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<Operador> Update(int id, [FromBody] Operador operador)
        {
            try
            {
                var operadorAtualizado = _operadorService.Update(id, operador);
                return Ok(operadorAtualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar operador.", error = ex.Message });
            }
        }

        /// <summary>
        /// Exclui um operador
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _operadorService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar operador.", error = ex.Message });
            }
        }

        /// <summary>
        /// Verifica se um usuário é operador
        /// </summary>
        [HttpGet("check/{usuarioId}")]
        public ActionResult<object> IsOperador(int usuarioId)
        {
            try
            {
                var isOperador = _operadorService.IsOperador(usuarioId);
                return Ok(new { usuarioId, isOperador });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao verificar se usuário é operador.", error = ex.Message });
            }
        }
    }
}
