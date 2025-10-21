using CycleTechAPI.Models;

namespace CycleTechAPI.DTOs
{
    public class LoginResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UsuarioLoginInfo? Usuario { get; set; }
    }

    public class UsuarioLoginInfo
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty; // "Usuario", "Administrador", "Operador"
        public AdministradorInfo? DadosAdministrador { get; set; }
        public OperadorInfo? DadosOperador { get; set; }
    }

    public class AdministradorInfo
    {
        public int Id { get; set; }
        public string? Cargo { get; set; }
        public string? Dominio { get; set; }
    }

    public class OperadorInfo
    {
        public int Id { get; set; }
        public string? Empresa { get; set; }
        public string? Equipe { get; set; }
    }
}
