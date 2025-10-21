using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class PontoColetaService
    {
        private readonly PontoColetaRepository _pontoColetaRepository;
        private readonly AdministradorRepository _administradorRepository;

        public PontoColetaService(
            PontoColetaRepository pontoColetaRepository,
            AdministradorRepository administradorRepository)
        {
            _pontoColetaRepository = pontoColetaRepository;
            _administradorRepository = administradorRepository;
        }

        public PontoColeta Create(PontoColeta pontoColeta)
        {
            if (string.IsNullOrWhiteSpace(pontoColeta.Nome))
            {
                throw new ArgumentException("Nome do ponto de coleta é obrigatório.", nameof(pontoColeta.Nome));
            }

            if (_pontoColetaRepository.NomeExists(pontoColeta.Nome))
            {
                throw new InvalidOperationException($"Já existe um ponto de coleta com o nome '{pontoColeta.Nome}'.");
            }
            if (pontoColeta.AdministradorId.HasValue)
            {
                var administrador = _administradorRepository.GetById(pontoColeta.AdministradorId.Value);
                if (administrador == null)
                {
                    throw new KeyNotFoundException($"Administrador com ID {pontoColeta.AdministradorId} não encontrado.");
                }
                pontoColeta.Administrador = administrador;
            }

            _pontoColetaRepository.Add(pontoColeta);
            return pontoColeta;
        }

        public PontoColeta? GetById(int id)
        {
            return _pontoColetaRepository.GetById(id);
        }

        public PontoColeta? GetByNome(string nome)
        {
            return _pontoColetaRepository.GetByNome(nome);
        }

        public List<PontoColeta> GetAll()
        {
            return _pontoColetaRepository.GetAll();
        }

        public List<PontoColeta> GetAtivos()
        {
            return _pontoColetaRepository.GetAtivos();
        }

        public List<PontoColeta> GetInativos()
        {
            return _pontoColetaRepository.GetInativos();
        }

        public List<PontoColeta> GetByAdministrador(int administradorId)
        {
            return _pontoColetaRepository.GetByAdministrador(administradorId);
        }

        public List<PontoColeta> Search(string termo)
        {
            if (string.IsNullOrWhiteSpace(termo))
            {
                throw new ArgumentException("Termo de busca não pode ser vazio.", nameof(termo));
            }

            return _pontoColetaRepository.Search(termo);
        }

        public PontoColeta Update(int id, PontoColeta pontoColetaAtualizado)
        {
            var pontoColetaExistente = _pontoColetaRepository.GetById(id);
            if (pontoColetaExistente == null)
            {
                throw new KeyNotFoundException($"Ponto de coleta com ID {id} não encontrado.");
            }

            // Validar nome obrigatório
            if (string.IsNullOrWhiteSpace(pontoColetaAtualizado.Nome))
            {
                throw new ArgumentException("Nome do ponto de coleta é obrigatório.", nameof(pontoColetaAtualizado.Nome));
            }

            // Validar nome único para outros pontos
            if (_pontoColetaRepository.NomeExistsForOther(pontoColetaAtualizado.Nome, id))
            {
                throw new InvalidOperationException($"Já existe outro ponto de coleta com o nome '{pontoColetaAtualizado.Nome}'.");
            }

            // Validar administrador se sendo alterado
            if (pontoColetaAtualizado.AdministradorId.HasValue)
            {
                var administrador = _administradorRepository.GetById(pontoColetaAtualizado.AdministradorId.Value);
                if (administrador == null)
                {
                    throw new KeyNotFoundException($"Administrador com ID {pontoColetaAtualizado.AdministradorId} não encontrado.");
                }
            }

            // Atualizar propriedades
            pontoColetaExistente.Nome = pontoColetaAtualizado.Nome;
            pontoColetaExistente.Endereco = pontoColetaAtualizado.Endereco;
            pontoColetaExistente.AdministradorId = pontoColetaAtualizado.AdministradorId;
            pontoColetaExistente.Status = pontoColetaAtualizado.Status;

            _pontoColetaRepository.Update(pontoColetaExistente);
            return pontoColetaExistente;
        }

        public void Delete(int id)
        {
            var pontoColeta = _pontoColetaRepository.GetById(id);
            if (pontoColeta == null)
            {
                throw new KeyNotFoundException($"Ponto de coleta com ID {id} não encontrado.");
            }

            _pontoColetaRepository.Delete(id);
        }

        public void Ativar(int id)
        {
            var pontoColeta = _pontoColetaRepository.GetById(id);
            if (pontoColeta == null)
            {
                throw new KeyNotFoundException($"Ponto de coleta com ID {id} não encontrado.");
            }

            pontoColeta.Status = true;
            _pontoColetaRepository.Update(pontoColeta);
        }

        public void Desativar(int id)
        {
            var pontoColeta = _pontoColetaRepository.GetById(id);
            if (pontoColeta == null)
            {
                throw new KeyNotFoundException($"Ponto de coleta com ID {id} não encontrado.");
            }

            pontoColeta.Status = false;
            _pontoColetaRepository.Update(pontoColeta);
        }

        public object GetEstatisticas()
        {
            return new
            {
                totalAtivos = _pontoColetaRepository.GetTotalAtivos(),
                totalInativos = _pontoColetaRepository.GetTotalInativos(),
                total = _pontoColetaRepository.GetAll().Count
            };
        }
    }
}
