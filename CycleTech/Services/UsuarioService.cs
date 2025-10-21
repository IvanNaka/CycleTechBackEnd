using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _usuarioRepository;

        public UsuarioService(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public Usuario Create(Usuario usuario)
        {
            // Validate email uniqueness
            if (!string.IsNullOrEmpty(usuario.Email) && _usuarioRepository.EmailExists(usuario.Email))
            {
                throw new InvalidOperationException("Email já está em uso.");
            }

            // Set default status if not specified
            if (!usuario.Status)
            {
                usuario.Status = true;
            }

            _usuarioRepository.Add(usuario);
            return usuario;
        }

        public Usuario? GetById(int id)
        {
            return _usuarioRepository.GetById(id);
        }

        public Usuario? GetByEmail(string email)
        {
            return _usuarioRepository.GetByEmail(email);
        }

        public List<Usuario> GetAll()
        {
            return _usuarioRepository.GetAll();
        }

        public List<Usuario> GetActive()
        {
            return _usuarioRepository.GetActive();
        }

        public Usuario Update(int id, Usuario usuarioAtualizado)
        {
            var usuarioExistente = _usuarioRepository.GetById(id);
            if (usuarioExistente == null)
            {
                throw new KeyNotFoundException($"Usuário com ID {id} não encontrado.");
            }

            // Validate email uniqueness for other users
            if (!string.IsNullOrEmpty(usuarioAtualizado.Email) && 
                _usuarioRepository.EmailExistsForOtherUser(usuarioAtualizado.Email, id))
            {
                throw new InvalidOperationException("Email já está em uso por outro usuário.");
            }

            // Update properties
            usuarioExistente.Email = usuarioAtualizado.Email;
            usuarioExistente.Nome = usuarioAtualizado.Nome;
            usuarioExistente.Status = usuarioAtualizado.Status;
            
            // Only update password if provided
            if (!string.IsNullOrEmpty(usuarioAtualizado.Senha))
            {
                usuarioExistente.Senha = usuarioAtualizado.Senha;
            }

            _usuarioRepository.Update(usuarioExistente);
            return usuarioExistente;
        }

        public void Delete(int id)
        {
            var usuario = _usuarioRepository.GetById(id);
            if (usuario == null)
            {
                throw new KeyNotFoundException($"Usuário com ID {id} não encontrado.");
            }

            _usuarioRepository.Delete(id);
        }

        public void DeactivateUser(int id)
        {
            var usuario = _usuarioRepository.GetById(id);
            if (usuario == null)
            {
                throw new KeyNotFoundException($"Usuário com ID {id} não encontrado.");
            }

            usuario.Status = false;
            _usuarioRepository.Update(usuario);
        }

        public void ActivateUser(int id)
        {
            var usuario = _usuarioRepository.GetById(id);
            if (usuario == null)
            {
                throw new KeyNotFoundException($"Usuário com ID {id} não encontrado.");
            }

            usuario.Status = true;
            _usuarioRepository.Update(usuario);
        }

        public bool ValidateCredentials(string email, string senha)
        {
            var usuario = _usuarioRepository.GetByEmail(email);
            return usuario != null && usuario.Senha == senha && usuario.Status;
        }
    }
}
