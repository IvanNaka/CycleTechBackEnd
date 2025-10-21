using CycleTechAPI.Models;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComunidadesController : ControllerBase
    {
        private readonly ComunidadeService _comunidadeService;

        public ComunidadesController(ComunidadeService comunidadeService)
        {
            _comunidadeService = comunidadeService;
        }

        /// <summary>
        /// Obtém todas as comunidades
        /// </summary>
        [HttpGet]
        public ActionResult<List<Comunidade>> GetAll()
        {
            try
            {
                var comunidades = _comunidadeService.GetAll();
                return Ok(comunidades);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar comunidades.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém uma comunidade por ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Comunidade> GetById(int id)
        {
            try
            {
                var comunidade = _comunidadeService.GetById(id);
                if (comunidade == null)
                {
                    return NotFound(new { message = $"Comunidade com ID {id} não encontrada." });
                }
                return Ok(comunidade);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar comunidade.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém comunidades por tipo
        /// </summary>
        [HttpGet("tipo/{tipo}")]
        public ActionResult<List<Comunidade>> GetByTipo(string tipo)
        {
            try
            {
                var comunidades = _comunidadeService.GetByTipo(tipo);
                return Ok(comunidades);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar comunidades por tipo.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém comunidades por localização
        /// </summary>
        [HttpGet("localizacao/{localizacao}")]
        public ActionResult<List<Comunidade>> GetByLocalizacao(string localizacao)
        {
            try
            {
                var comunidades = _comunidadeService.GetByLocalizacao(localizacao);
                return Ok(comunidades);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar comunidades por localização.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cria uma nova comunidade
        /// </summary>
        [HttpPost]
        public ActionResult<Comunidade> Create([FromBody] Comunidade comunidade)
        {
            try
            {
                var novaComunidade = _comunidadeService.Create(comunidade);
                return CreatedAtAction(nameof(GetById), new { id = novaComunidade.Id }, novaComunidade);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao criar comunidade.", error = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza uma comunidade existente
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<Comunidade> Update(int id, [FromBody] Comunidade comunidade)
        {
            try
            {
                var comunidadeAtualizada = _comunidadeService.Update(id, comunidade);
                return Ok(comunidadeAtualizada);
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
                return StatusCode(500, new { message = "Erro ao atualizar comunidade.", error = ex.Message });
            }
        }

        /// <summary>
        /// Exclui uma comunidade
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _comunidadeService.Delete(id);
                return NoContent();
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
                return StatusCode(500, new { message = "Erro ao deletar comunidade.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém a quantidade de usuários em uma comunidade
        /// </summary>
        [HttpGet("{id}/usuarios/count")]
        public ActionResult<object> GetUsuariosCount(int id)
        {
            try
            {
                var count = _comunidadeService.GetUsuariosCount(id);
                return Ok(new { comunidadeId = id, quantidadeUsuarios = count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao contar usuários.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém todos os usuários de uma comunidade
        /// </summary>
        [HttpGet("{id}/usuarios")]
        public ActionResult<List<Usuario>> GetUsuarios(int id)
        {
            try
            {
                var usuarios = _comunidadeService.GetUsuarios(id);
                return Ok(usuarios);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar usuários da comunidade.", error = ex.Message });
            }
        }
    }
}
