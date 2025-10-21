using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class MaterialService
    {
        private readonly MaterialRepository _materialRepository;

        public MaterialService(MaterialRepository materialRepository)
        {
            _materialRepository = materialRepository;
        }

        public Material Create(Material material)
        {
            // Validar nome obrigatório
            if (string.IsNullOrWhiteSpace(material.Nome))
            {
                throw new ArgumentException("Nome do material é obrigatório.", nameof(material.Nome));
            }

            // Validar nome único
            if (_materialRepository.NomeExists(material.Nome))
            {
                throw new InvalidOperationException($"Já existe um material com o nome '{material.Nome}'.");
            }

            // Definir unidade de medida padrão se não especificada
            if (string.IsNullOrWhiteSpace(material.UnidadeMedida))
            {
                material.UnidadeMedida = "kg";
            }

            _materialRepository.Add(material);
            return material;
        }

        public Material? GetById(int id)
        {
            return _materialRepository.GetById(id);
        }

        public Material? GetByNome(string nome)
        {
            return _materialRepository.GetByNome(nome);
        }

        public List<Material> GetAll()
        {
            return _materialRepository.GetAll();
        }

        public List<Material> GetByUnidadeMedida(string unidadeMedida)
        {
            if (string.IsNullOrWhiteSpace(unidadeMedida))
            {
                throw new ArgumentException("Unidade de medida não pode ser vazia.", nameof(unidadeMedida));
            }

            return _materialRepository.GetByUnidadeMedida(unidadeMedida);
        }

        public List<Material> Search(string termo)
        {
            if (string.IsNullOrWhiteSpace(termo))
            {
                throw new ArgumentException("Termo de busca não pode ser vazio.", nameof(termo));
            }

            return _materialRepository.Search(termo);
        }

        public Material Update(int id, Material materialAtualizado)
        {
            var materialExistente = _materialRepository.GetById(id);
            if (materialExistente == null)
            {
                throw new KeyNotFoundException($"Material com ID {id} não encontrado.");
            }

            // Validar nome obrigatório
            if (string.IsNullOrWhiteSpace(materialAtualizado.Nome))
            {
                throw new ArgumentException("Nome do material é obrigatório.", nameof(materialAtualizado.Nome));
            }

            // Validar nome único para outros materiais
            if (_materialRepository.NomeExistsForOther(materialAtualizado.Nome, id))
            {
                throw new InvalidOperationException($"Já existe outro material com o nome '{materialAtualizado.Nome}'.");
            }

            // Atualizar propriedades
            materialExistente.Nome = materialAtualizado.Nome;
            materialExistente.Descricao = materialAtualizado.Descricao;
            materialExistente.UnidadeMedida = materialAtualizado.UnidadeMedida ?? "kg";

            _materialRepository.Update(materialExistente);
            return materialExistente;
        }

        public void Delete(int id)
        {
            var material = _materialRepository.GetById(id);
            if (material == null)
            {
                throw new KeyNotFoundException($"Material com ID {id} não encontrado.");
            }

            _materialRepository.Delete(id);
        }
    }
}
