using CycleTechAPI.Models;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministradoresController : ControllerBase
    {
        private readonly AdministradorService _administradorService;

        public AdministradoresController(AdministradorService administradorService)
        {
            _administradorService = administradorService;
        }

        [HttpGet]
        public ActionResult<List<Administrador>> GetAll()
        {
            try
            {
                var administradores = _administradorService.GetAll();
                return Ok(administradores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar administradores.", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<Administrador> GetById(int id)
        {
            try
            {
                var administrador = _administradorService.GetById(id);
                if (administrador == null)
                {
                    return NotFound(new { message = $"Administrador com ID {id} não encontrado." });
                }
                return Ok(administrador);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar administrador.", error = ex.Message });
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public ActionResult<Administrador> GetByUsuarioId(int usuarioId)
        {
            try
            {
                var administrador = _administradorService.GetByUsuarioId(usuarioId);
                if (administrador == null)
                {
                    return NotFound(new { message = $"Administrador para o usuário ID {usuarioId} não encontrado." });
                }
                return Ok(administrador);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar administrador.", error = ex.Message });
            }
        }

        [HttpGet("dominio/{dominio}")]
        public ActionResult<List<Administrador>> GetByDominio(string dominio)
        {
            try
            {
                var administradores = _administradorService.GetByDominio(dominio);
                return Ok(administradores);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar administradores por domínio.", error = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult<Administrador> Create([FromBody] Administrador administrador)
        {
            try
            {
                var novoAdministrador = _administradorService.Create(administrador);
                return CreatedAtAction(nameof(GetById), new { id = novoAdministrador.Id }, novoAdministrador);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar administrador.", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public ActionResult<Administrador> Update(int id, [FromBody] Administrador administrador)
        {
            try
            {
                var administradorAtualizado = _administradorService.Update(id, administrador);
                return Ok(administradorAtualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar administrador.", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _administradorService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar administrador.", error = ex.Message });
            }
        }

        [HttpGet("check/{usuarioId}")]
        public ActionResult<bool> IsAdministrador(int usuarioId)
        {
            try
            {
                var isAdmin = _administradorService.IsAdministrador(usuarioId);
                return Ok(new { usuarioId, isAdministrador = isAdmin });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao verificar se usuário é administrador.", error = ex.Message });
            }
        }
    }
}
