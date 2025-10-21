using CycleTechAPI.DTOs;
using CycleTechAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CycleTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Realiza o login de um usuário
        /// </summary>
        /// <param name="loginDTO">Credenciais de login</param>
        /// <returns>Informações do usuário logado</returns>
        [HttpPost("login")]
        public ActionResult<LoginResponseDTO> Login([FromBody] LoginDTO loginDTO)
        {
            try
            {
                var response = _authService.Login(loginDTO);

                if (!response.Success)
                {
                    return Unauthorized(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = $"Erro ao realizar login: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Registra um novo usuário
        /// </summary>
        /// <param name="registerDTO">Dados de registro</param>
        /// <returns>Informações do usuário registrado</returns>
        [HttpPost("registro")]
        public ActionResult<LoginResponseDTO> Register([FromBody] RegisterDTO registerDTO)
        {
            try
            {
                var response = _authService.Register(registerDTO);

                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return CreatedAtAction(nameof(GetUserInfo), new { id = response.Usuario?.Id }, response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = $"Erro ao registrar usuário: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Obtém informações do usuário logado
        /// </summary>
        /// <param name="id">ID do usuário</param>
        /// <returns>Informações completas do usuário</returns>
        [HttpGet("user/{id}")]
        public ActionResult<LoginResponseDTO> GetUserInfo(int id)
        {
            try
            {
                var response = _authService.GetUserInfo(id);

                if (!response.Success)
                {
                    return NotFound(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = $"Erro ao obter informações do usuário: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Verifica se um email já está cadastrado
        /// </summary>
        /// <param name="email">Email a ser verificado</param>
        /// <returns>True se o email existe, False caso contrário</returns>
        [HttpGet("verificar-email/{email}")]
        public ActionResult<object> CheckEmail(string email)
        {
            try
            {
                var exists = _authService.Register(new RegisterDTO { Email = email, Senha = "", Nome = "" }).Success == false;
                return Ok(new { exists = !exists, email });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro ao verificar email: {ex.Message}" });
            }
        }
    }
}
