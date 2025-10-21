using CycleTechAPI.Models;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MateriaisController : ControllerBase
    {
        private readonly MaterialService _materialService;

        public MateriaisController(MaterialService materialService)
        {
            _materialService = materialService;
        }

        /// <summary>
        /// Obtém todos os materiais
        /// </summary>
        [HttpGet]
        public ActionResult<List<Material>> GetAll()
        {
            try
            {
                var materiais = _materialService.GetAll();
                return Ok(materiais);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar materiais.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um material por ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Material> GetById(int id)
        {
            try
            {
                var material = _materialService.GetById(id);
                if (material == null)
                {
                    return NotFound(new { message = $"Material com ID {id} não encontrado." });
                }
                return Ok(material);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar material.", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtém um material por nome
        /// </summary>
        [HttpGet("nome/{nome}")]
        public ActionResult<Material> GetByNome(string nome)
        {
            try
            {
                var material = _materialService.GetByNome(nome);
                if (material == null)
                {
                    return NotFound(new { message = $"Material com nome '{nome}' não encontrado." });
                }
                return Ok(material);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar material.", error = ex.Message });
            }
        }

        /// <summary>
        /// Busca materiais por unidade de medida
        /// </summary>
        [HttpGet("unidade/{unidadeMedida}")]
        public ActionResult<List<Material>> GetByUnidadeMedida(string unidadeMedida)
        {
            try
            {
                var materiais = _materialService.GetByUnidadeMedida(unidadeMedida);
                return Ok(materiais);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar materiais por unidade.", error = ex.Message });
            }
        }

        /// <summary>
        /// Pesquisa materiais por termo
        /// </summary>
        [HttpGet("search/{termo}")]
        public ActionResult<List<Material>> Search(string termo)
        {
            try
            {
                var materiais = _materialService.Search(termo);
                return Ok(materiais);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao pesquisar materiais.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cria um novo material
        /// </summary>
        [HttpPost]
        public ActionResult<Material> Create([FromBody] Material material)
        {
            try
            {
                var novoMaterial = _materialService.Create(material);
                return CreatedAtAction(nameof(GetById), new { id = novoMaterial.Id }, novoMaterial);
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
                return StatusCode(500, new { message = "Erro ao criar material.", error = ex.Message });
            }
        }

        /// <summary>
        /// Atualiza um material existente
        /// </summary>
        [HttpPut("{id}")]
        public ActionResult<Material> Update(int id, [FromBody] Material material)
        {
            try
            {
                var materialAtualizado = _materialService.Update(id, material);
                return Ok(materialAtualizado);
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
                return StatusCode(500, new { message = "Erro ao atualizar material.", error = ex.Message });
            }
        }

        /// <summary>
        /// Exclui um material
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _materialService.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar material.", error = ex.Message });
            }
        }
    }
}
