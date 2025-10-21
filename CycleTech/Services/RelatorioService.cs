using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class RelatorioService
    {
        private readonly RelatorioRepository _relatorioRepository;
        private readonly ComunidadeRepository _comunidadeRepository;
        private readonly MaterialRepository _materialRepository;
        private readonly PontoColetaRepository _pontoColetaRepository;

        public RelatorioService(
            RelatorioRepository relatorioRepository,
            ComunidadeRepository comunidadeRepository,
            MaterialRepository materialRepository,
            PontoColetaRepository pontoColetaRepository)
        {
            _relatorioRepository = relatorioRepository;
            _comunidadeRepository = comunidadeRepository;
            _materialRepository = materialRepository;
            _pontoColetaRepository = pontoColetaRepository;
        }

        public Relatorio Create(Relatorio relatorio)
        {
            // Validar ponto de coleta obrigatório
            var pontoColeta = _pontoColetaRepository.GetById(relatorio.PontoColetaId);
            if (pontoColeta == null)
            {
                throw new KeyNotFoundException($"Ponto de coleta com ID {relatorio.PontoColetaId} não encontrado.");
            }

            // Validar comunidade se fornecida
            if (relatorio.ComunidadeId.HasValue)
            {
                var comunidade = _comunidadeRepository.GetById(relatorio.ComunidadeId.Value);
                if (comunidade == null)
                {
                    throw new KeyNotFoundException($"Comunidade com ID {relatorio.ComunidadeId} não encontrada.");
                }
            }

            // Validar material se fornecido
            if (relatorio.MaterialId.HasValue)
            {
                var material = _materialRepository.GetById(relatorio.MaterialId.Value);
                if (material == null)
                {
                    throw new KeyNotFoundException($"Material com ID {relatorio.MaterialId} não encontrado.");
                }
            }

            // Definir data de geração se não especificada
            if (relatorio.DataGeracao == default)
            {
                relatorio.DataGeracao = DateTime.Now;
            }

            // Inicializar lista de coletas se necessário
            if (relatorio.ListaColetas == null)
            {
                relatorio.ListaColetas = new List<Coleta>();
            }

            _relatorioRepository.Add(relatorio);
            return relatorio;
        }

        public Relatorio? GetById(int id)
        {
            return _relatorioRepository.GetById(id);
        }

        public List<Relatorio> GetAll()
        {
            return _relatorioRepository.GetAll();
        }

        public List<Relatorio> GetByComunidade(int comunidadeId)
        {
            var comunidade = _comunidadeRepository.GetById(comunidadeId);
            if (comunidade == null)
            {
                throw new KeyNotFoundException($"Comunidade com ID {comunidadeId} não encontrada.");
            }

            return _relatorioRepository.GetByComunidade(comunidadeId);
        }

        public List<Relatorio> GetByMaterial(int materialId)
        {
            var material = _materialRepository.GetById(materialId);
            if (material == null)
            {
                throw new KeyNotFoundException($"Material com ID {materialId} não encontrado.");
            }

            return _relatorioRepository.GetByMaterial(materialId);
        }

        public List<Relatorio> GetByPontoColeta(int pontoColetaId)
        {
            var pontoColeta = _pontoColetaRepository.GetById(pontoColetaId);
            if (pontoColeta == null)
            {
                throw new KeyNotFoundException($"Ponto de coleta com ID {pontoColetaId} não encontrado.");
            }

            return _relatorioRepository.GetByPontoColeta(pontoColetaId);
        }

        public List<Relatorio> GetByDataRange(DateTime dataInicio, DateTime dataFim)
        {
            if (dataInicio > dataFim)
            {
                throw new ArgumentException("Data inicial não pode ser maior que data final.");
            }

            return _relatorioRepository.GetByDataRange(dataInicio, dataFim);
        }

        public List<Relatorio> GetRecentes(int quantidade = 10)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(quantidade));
            }

            return _relatorioRepository.GetRecentes(quantidade);
        }

        public Relatorio Update(int id, Relatorio relatorioAtualizado)
        {
            var relatorioExistente = _relatorioRepository.GetById(id);
            if (relatorioExistente == null)
            {
                throw new KeyNotFoundException($"Relatório com ID {id} não encontrado.");
            }

            // Validar ponto de coleta
            var pontoColeta = _pontoColetaRepository.GetById(relatorioAtualizado.PontoColetaId);
            if (pontoColeta == null)
            {
                throw new KeyNotFoundException($"Ponto de coleta com ID {relatorioAtualizado.PontoColetaId} não encontrado.");
            }

            // Validar comunidade se fornecida
            if (relatorioAtualizado.ComunidadeId.HasValue)
            {
                var comunidade = _comunidadeRepository.GetById(relatorioAtualizado.ComunidadeId.Value);
                if (comunidade == null)
                {
                    throw new KeyNotFoundException($"Comunidade com ID {relatorioAtualizado.ComunidadeId} não encontrada.");
                }
            }

            // Validar material se fornecido
            if (relatorioAtualizado.MaterialId.HasValue)
            {
                var material = _materialRepository.GetById(relatorioAtualizado.MaterialId.Value);
                if (material == null)
                {
                    throw new KeyNotFoundException($"Material com ID {relatorioAtualizado.MaterialId} não encontrado.");
                }
            }

            // Atualizar propriedades
            relatorioExistente.ComunidadeId = relatorioAtualizado.ComunidadeId;
            relatorioExistente.MaterialId = relatorioAtualizado.MaterialId;
            relatorioExistente.PontoColetaId = relatorioAtualizado.PontoColetaId;
            relatorioExistente.Titulo = relatorioAtualizado.Titulo;
            relatorioExistente.Conteudo = relatorioAtualizado.Conteudo;

            _relatorioRepository.Update(relatorioExistente);
            return relatorioExistente;
        }

        public void Delete(int id)
        {
            var relatorio = _relatorioRepository.GetById(id);
            if (relatorio == null)
            {
                throw new KeyNotFoundException($"Relatório com ID {id} não encontrado.");
            }

            _relatorioRepository.Delete(id);
        }

        public object GetEstatisticas()
        {
            var totalRelatorios = _relatorioRepository.GetAll().Count;
            var relatoriosRecentes = _relatorioRepository.GetRecentes(5);

            return new
            {
                totalRelatorios,
                ultimosRelatorios = relatoriosRecentes.Select(r => new
                {
                    r.Id,
                    r.Titulo,
                    r.DataGeracao
                })
            };
        }

        public int GetTotalByComunidade(int comunidadeId)
        {
            return _relatorioRepository.GetTotalByComunidade(comunidadeId);
        }

        public int GetTotalByPontoColeta(int pontoColetaId)
        {
            return _relatorioRepository.GetTotalByPontoColeta(pontoColetaId);
        }
    }
}
