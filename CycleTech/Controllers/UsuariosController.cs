using CycleTechAPI.Models;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public ActionResult<List<Usuario>> GetAll()
        {
            try
            {
                var usuarios = _usuarioService.GetAll();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar usuários.", error = ex.Message });
            }
        }

        [HttpGet("active")]
        public ActionResult<List<Usuario>> GetActive()
        {
            try
            {
                var usuarios = _usuarioService.GetActive();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar usuários ativos.", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<Usuario> GetById(int id)
        {
            try
            {
                var usuario = _usuarioService.GetById(id);
                if (usuario == null)
                {
                    return NotFound(new { message = $"Usuário com ID {id} não encontrado." });
                }
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar usuário.", error = ex.Message });
            }
        }

        [HttpGet("email/{email}")]
        public ActionResult<Usuario> GetByEmail(string email)
        {
            try
            {
                var usuario = _usuarioService.GetByEmail(email);
                if (usuario == null)
                {
                    return NotFound(new { message = $"Usuário com email {email} não encontrado." });
                }
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar usuário.", error = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult<Usuario> Create([FromBody] Usuario usuario)
        {
            try
            {
                var novoUsuario = _usuarioService.Create(usuario);
                return CreatedAtAction(nameof(GetById), new { id = novoUsuario.Id }, novoUsuario);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar usuário.", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public ActionResult<Usuario> Update(int id, [FromBody] Usuario usuario)
        {
            try
            {
                var usuarioAtualizado = _usuarioService.Update(id, usuario);
                return Ok(usuarioAtualizado);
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
                return StatusCode(500, new { message = "Erro ao atualizar usuário.", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _usuarioService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar usuário.", error = ex.Message });
            }
        }

    }
}
