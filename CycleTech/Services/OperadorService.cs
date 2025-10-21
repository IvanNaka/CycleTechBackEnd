using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class OperadorService
    {
        private readonly OperadorRepository _operadorRepository;
        private readonly UsuarioRepository _usuarioRepository;

        public OperadorService(
            OperadorRepository operadorRepository,
            UsuarioRepository usuarioRepository)
        {
            _operadorRepository = operadorRepository;
            _usuarioRepository = usuarioRepository;
        }

        public Operador Create(Operador operador)
        {
            // Validar usuario existe
            if (operador.UsuarioId.HasValue)
            {
                var usuario = _usuarioRepository.GetById(operador.UsuarioId.Value);
                if (usuario == null)
                {
                    throw new KeyNotFoundException($"Usuário com ID {operador.UsuarioId} não encontrado.");
                }

                // Verificar se usuario já é operador
                if (_operadorRepository.UsuarioIsOperador(operador.UsuarioId.Value))
                {
                    throw new InvalidOperationException("Este usuário já é um operador.");
                }
            }

            // Validar campos obrigatórios
            if (string.IsNullOrWhiteSpace(operador.Empresa))
            {
                throw new ArgumentException("Empresa é obrigatória.", nameof(operador.Empresa));
            }

            _operadorRepository.Add(operador);
            return operador;
        }

        public Operador? GetById(int id)
        {
            return _operadorRepository.GetById(id);
        }

        public Operador? GetByUsuarioId(int usuarioId)
        {
            return _operadorRepository.GetByUsuarioId(usuarioId);
        }

        public List<Operador> GetAll()
        {
            return _operadorRepository.GetAll();
        }

        public List<Operador> GetByEmpresa(string empresa)
        {
            if (string.IsNullOrWhiteSpace(empresa))
            {
                throw new ArgumentException("Empresa não pode ser vazia.", nameof(empresa));
            }

            return _operadorRepository.GetByEmpresa(empresa);
        }

        public Operador Update(int id, Operador operadorAtualizado)
        {
            var operadorExistente = _operadorRepository.GetById(id);
            if (operadorExistente == null)
            {
                throw new KeyNotFoundException($"Operador com ID {id} não encontrado.");
            }

            // Validar usuario se sendo alterado
            if (operadorAtualizado.UsuarioId.HasValue && 
                operadorAtualizado.UsuarioId != operadorExistente.UsuarioId)
            {
                var usuario = _usuarioRepository.GetById(operadorAtualizado.UsuarioId.Value);
                if (usuario == null)
                {
                    throw new KeyNotFoundException($"Usuário com ID {operadorAtualizado.UsuarioId} não encontrado.");
                }

                // Verificar se novo usuario já é operador
                if (_operadorRepository.UsuarioIsOperador(operadorAtualizado.UsuarioId.Value))
                {
                    throw new InvalidOperationException("Este usuário já é um operador.");
                }
            }

            // Validar campos obrigatórios
            if (string.IsNullOrWhiteSpace(operadorAtualizado.Empresa))
            {
                throw new ArgumentException("Empresa é obrigatória.", nameof(operadorAtualizado.Empresa));
            }

            // Atualizar propriedades
            operadorExistente.UsuarioId = operadorAtualizado.UsuarioId;
            operadorExistente.Empresa = operadorAtualizado.Empresa;
            operadorExistente.Equipe = operadorAtualizado.Equipe;

            _operadorRepository.Update(operadorExistente);
            return operadorExistente;
        }

        public void Delete(int id)
        {
            var operador = _operadorRepository.GetById(id);
            if (operador == null)
            {
                throw new KeyNotFoundException($"Operador com ID {id} não encontrado.");
            }

            _operadorRepository.Delete(id);
        }

        public bool IsOperador(int usuarioId)
        {
            return _operadorRepository.UsuarioIsOperador(usuarioId);
        }
    }
}
