using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class ComunidadeService
    {
        private readonly ComunidadeRepository _comunidadeRepository;

        public ComunidadeService(ComunidadeRepository comunidadeRepository)
        {
            _comunidadeRepository = comunidadeRepository;
        }

        public Comunidade Create(Comunidade comunidade)
        {
            // Validar campos obrigatórios
            if (string.IsNullOrWhiteSpace(comunidade.Tipo))
            {
                throw new ArgumentException("Tipo da comunidade é obrigatório.", nameof(comunidade.Tipo));
            }

            if (string.IsNullOrWhiteSpace(comunidade.Localizacao))
            {
                throw new ArgumentException("Localização da comunidade é obrigatória.", nameof(comunidade.Localizacao));
            }

            // Inicializar lista de usuários se necessário
            if (comunidade.ListaUsuarios == null)
            {
                comunidade.ListaUsuarios = new List<Usuario>();
            }

            _comunidadeRepository.Add(comunidade);
            return comunidade;
        }

        public Comunidade? GetById(int id)
        {
            return _comunidadeRepository.GetById(id);
        }

        public List<Comunidade> GetAll()
        {
            return _comunidadeRepository.GetAll();
        }

        public List<Comunidade> GetByTipo(string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
            {
                throw new ArgumentException("Tipo não pode ser vazio.", nameof(tipo));
            }

            return _comunidadeRepository.GetByTipo(tipo);
        }

        public List<Comunidade> GetByLocalizacao(string localizacao)
        {
            if (string.IsNullOrWhiteSpace(localizacao))
            {
                throw new ArgumentException("Localização não pode ser vazia.", nameof(localizacao));
            }

            return _comunidadeRepository.GetByLocalizacao(localizacao);
        }

        public Comunidade Update(int id, Comunidade comunidadeAtualizada)
        {
            var comunidadeExistente = _comunidadeRepository.GetById(id);
            if (comunidadeExistente == null)
            {
                throw new KeyNotFoundException($"Comunidade com ID {id} não encontrada.");
            }

            // Validar campos
            if (string.IsNullOrWhiteSpace(comunidadeAtualizada.Tipo))
            {
                throw new ArgumentException("Tipo da comunidade é obrigatório.", nameof(comunidadeAtualizada.Tipo));
            }

            if (string.IsNullOrWhiteSpace(comunidadeAtualizada.Localizacao))
            {
                throw new ArgumentException("Localização da comunidade é obrigatória.", nameof(comunidadeAtualizada.Localizacao));
            }

            // Atualizar propriedades
            comunidadeExistente.Tipo = comunidadeAtualizada.Tipo;
            comunidadeExistente.Localizacao = comunidadeAtualizada.Localizacao;

            _comunidadeRepository.Update(comunidadeExistente);
            return comunidadeExistente;
        }

        public void Delete(int id)
        {
            var comunidade = _comunidadeRepository.GetById(id);
            if (comunidade == null)
            {
                throw new KeyNotFoundException($"Comunidade com ID {id} não encontrada.");
            }

            // Verificar se há usuários vinculados
            var usuariosCount = _comunidadeRepository.GetUsuariosCount(id);
            if (usuariosCount > 0)
            {
                throw new InvalidOperationException($"Não é possível excluir a comunidade. Existem {usuariosCount} usuário(s) vinculado(s).");
            }

            _comunidadeRepository.Delete(id);
        }

        public int GetUsuariosCount(int comunidadeId)
        {
            return _comunidadeRepository.GetUsuariosCount(comunidadeId);
        }

        public List<Usuario> GetUsuarios(int comunidadeId)
        {
            var comunidade = _comunidadeRepository.GetById(comunidadeId);
            if (comunidade == null)
            {
                throw new KeyNotFoundException($"Comunidade com ID {comunidadeId} não encontrada.");
            }

            return _comunidadeRepository.GetUsuariosByComunidade(comunidadeId);
        }
    }
}
