using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class AdministradorService
    {
        private readonly AdministradorRepository _administradorRepository;
        private readonly UsuarioRepository _usuarioRepository;

        public AdministradorService(
            AdministradorRepository administradorRepository,
            UsuarioRepository usuarioRepository)
        {
            _administradorRepository = administradorRepository;
            _usuarioRepository = usuarioRepository;
        }

        public Administrador Create(Administrador administrador)
        {
            // Validate usuario exists
            if (administrador.UsuarioId.HasValue)
            {
                var usuario = _usuarioRepository.GetById(administrador.UsuarioId.Value);
                if (usuario == null)
                {
                    throw new KeyNotFoundException($"Usuário com ID {administrador.UsuarioId} não encontrado.");
                }

                // Check if usuario is already an administrador
                if (_administradorRepository.UsuarioIsAdministrador(administrador.UsuarioId.Value))
                {
                    throw new InvalidOperationException("Este usuário já é um administrador.");
                }
            }

            _administradorRepository.Add(administrador);
            return administrador;
        }

        public Administrador? GetById(int id)
        {
            return _administradorRepository.GetById(id);
        }

        public Administrador? GetByUsuarioId(int usuarioId)
        {
            return _administradorRepository.GetByUsuarioId(usuarioId);
        }

        public List<Administrador> GetAll()
        {
            return _administradorRepository.GetAll();
        }

        public List<Administrador> GetByDominio(string dominio)
        {
            if (string.IsNullOrWhiteSpace(dominio))
            {
                throw new ArgumentException("Domínio não pode ser vazio.", nameof(dominio));
            }

            return _administradorRepository.GetByDominio(dominio);
        }

        public Administrador Update(int id, Administrador administradorAtualizado)
        {
            var administradorExistente = _administradorRepository.GetById(id);
            if (administradorExistente == null)
            {
                throw new KeyNotFoundException($"Administrador com ID {id} não encontrado.");
            }

            // Validate usuario if being changed
            if (administradorAtualizado.UsuarioId.HasValue && 
                administradorAtualizado.UsuarioId != administradorExistente.UsuarioId)
            {
                var usuario = _usuarioRepository.GetById(administradorAtualizado.UsuarioId.Value);
                if (usuario == null)
                {
                    throw new KeyNotFoundException($"Usuário com ID {administradorAtualizado.UsuarioId} não encontrado.");
                }

                // Check if new usuario is already an administrador
                if (_administradorRepository.UsuarioIsAdministrador(administradorAtualizado.UsuarioId.Value))
                {
                    throw new InvalidOperationException("Este usuário já é um administrador.");
                }
            }

            // Update properties
            administradorExistente.UsuarioId = administradorAtualizado.UsuarioId;
            administradorExistente.Cargo = administradorAtualizado.Cargo;
            administradorExistente.Dominio = administradorAtualizado.Dominio;

            _administradorRepository.Update(administradorExistente);
            return administradorExistente;
        }

        public void Delete(int id)
        {
            var administrador = _administradorRepository.GetById(id);
            if (administrador == null)
            {
                throw new KeyNotFoundException($"Administrador com ID {id} não encontrado.");
            }

            _administradorRepository.Delete(id);
        }

        public bool IsAdministrador(int usuarioId)
        {
            return _administradorRepository.UsuarioIsAdministrador(usuarioId);
        }
    }
}
