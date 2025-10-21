using CycleTechAPI.DTOs;
using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class AuthService
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly AdministradorRepository _administradorRepository;
        private readonly OperadorRepository _operadorRepository;

        public AuthService(
            UsuarioRepository usuarioRepository,
            AdministradorRepository administradorRepository,
            OperadorRepository operadorRepository)
        {
            _usuarioRepository = usuarioRepository;
            _administradorRepository = administradorRepository;
            _operadorRepository = operadorRepository;
        }

        public LoginResponseDTO Login(LoginDTO loginDTO)
        {
            // Buscar usuário por email
            var usuario = _usuarioRepository.GetByEmail(loginDTO.Email);

            if (usuario == null)
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Email ou senha inválidos."
                };
            }

            // Verificar senha (sem criptografia conforme solicitado)
            if (usuario.Senha != loginDTO.Senha)
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Email ou senha inválidos."
                };
            }

            // Verificar se o usuário está ativo
            if (!usuario.Status)
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Usuário inativo. Entre em contato com o administrador."
                };
            }

            // Criar resposta de login
            var usuarioInfo = new UsuarioLoginInfo
            {
                Id = usuario.Id,
                Email = usuario.Email ?? string.Empty,
                Nome = usuario.Nome ?? string.Empty,
                TipoUsuario = "Usuario"
            };

            // Verificar se é administrador
            var administrador = _administradorRepository.GetByUsuarioId(usuario.Id);
            if (administrador != null)
            {
                usuarioInfo.TipoUsuario = "Administrador";
                usuarioInfo.DadosAdministrador = new AdministradorInfo
                {
                    Id = administrador.Id,
                    Cargo = administrador.Cargo,
                    Dominio = administrador.Dominio
                };
            }
            else
            {
                // Verificar se é operador
                var operador = _operadorRepository.GetByUsuarioId(usuario.Id);
                if (operador != null)
                {
                    usuarioInfo.TipoUsuario = "Operador";
                    usuarioInfo.DadosOperador = new OperadorInfo
                    {
                        Id = operador.Id,
                        Empresa = operador.Empresa,
                        Equipe = operador.Equipe
                    };
                }
            }

            return new LoginResponseDTO
            {
                Success = true,
                Message = "Login realizado com sucesso.",
                Usuario = usuarioInfo
            };
        }

        public LoginResponseDTO Register(RegisterDTO registerDTO)
        {
            // Validar se email já existe
            if (_usuarioRepository.EmailExists(registerDTO.Email))
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Email já está cadastrado."
                };
            }

            // Validar campos obrigatórios
            if (string.IsNullOrWhiteSpace(registerDTO.Email) ||
                string.IsNullOrWhiteSpace(registerDTO.Senha) ||
                string.IsNullOrWhiteSpace(registerDTO.Nome))
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Email, senha e nome são obrigatórios."
                };
            }

            // Criar novo usuário
            var novoUsuario = new Usuario
            {
                Email = registerDTO.Email,
                Senha = registerDTO.Senha,
                Nome = registerDTO.Nome,
                Status = true
            };

            _usuarioRepository.Add(novoUsuario);

            // Retornar resposta de sucesso
            var usuarioInfo = new UsuarioLoginInfo
            {
                Id = novoUsuario.Id,
                Email = novoUsuario.Email ?? string.Empty,
                Nome = novoUsuario.Nome ?? string.Empty,
                TipoUsuario = "Usuario"
            };

            return new LoginResponseDTO
            {
                Success = true,
                Message = "Usuário registrado com sucesso.",
                Usuario = usuarioInfo
            };
        }

        public LoginResponseDTO GetUserInfo(int usuarioId)
        {
            var usuario = _usuarioRepository.GetById(usuarioId);

            if (usuario == null)
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Usuário não encontrado."
                };
            }

            var usuarioInfo = new UsuarioLoginInfo
            {
                Id = usuario.Id,
                Email = usuario.Email ?? string.Empty,
                Nome = usuario.Nome ?? string.Empty,
                TipoUsuario = "Usuario"
            };

            // Verificar se é administrador
            var administrador = _administradorRepository.GetByUsuarioId(usuario.Id);
            if (administrador != null)
            {
                usuarioInfo.TipoUsuario = "Administrador";
                usuarioInfo.DadosAdministrador = new AdministradorInfo
                {
                    Id = administrador.Id,
                    Cargo = administrador.Cargo,
                    Dominio = administrador.Dominio
                };
            }
            else
            {
                // Verificar se é operador
                var operador = _operadorRepository.GetByUsuarioId(usuario.Id);
                if (operador != null)
                {
                    usuarioInfo.TipoUsuario = "Operador";
                    usuarioInfo.DadosOperador = new OperadorInfo
                    {
                        Id = operador.Id,
                        Empresa = operador.Empresa,
                        Equipe = operador.Equipe
                    };
                }
            }

            return new LoginResponseDTO
            {
                Success = true,
                Message = "Informações do usuário obtidas com sucesso.",
                Usuario = usuarioInfo
            };
        }
    }
}
