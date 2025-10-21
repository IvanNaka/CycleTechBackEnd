using CycleTechAPI.DTOs;
using CycleTechAPI.Models;
using CycleTechAPI.Repositories;

namespace CycleTechAPI.Services
{
    public class ColetaService
    {
        private readonly ColetaRepository _coletaRepository;
        private readonly PontoColetaRepository _pontoColetaRepository;
        private readonly OperadorRepository _operadorRepository;
        private readonly MaterialRepository _materialRepository;

        public ColetaService(
            ColetaRepository coletaRepository,
            PontoColetaRepository pontoColetaRepository,
            OperadorRepository operadorRepository,
            MaterialRepository materialRepository)
        {
            _coletaRepository = coletaRepository;
            _pontoColetaRepository = pontoColetaRepository;
            _operadorRepository = operadorRepository;
            _materialRepository = materialRepository;
        }

        public ColetaResponseDTO Create(ColetaDTO coletaDTO)
        {
            // Validar ponto de coleta
            if (coletaDTO.PontoColetaId.HasValue)
            {
                var pontoColeta = _pontoColetaRepository.GetById(coletaDTO.PontoColetaId.Value);
                if (pontoColeta == null)
                {
                    throw new KeyNotFoundException($"Ponto de coleta com ID {coletaDTO.PontoColetaId} não encontrado.");
                }
            }

            // Validar operador
            if (coletaDTO.OperadorId.HasValue)
            {
                var operador = _operadorRepository.GetById(coletaDTO.OperadorId.Value);
                if (operador == null)
                {
                    throw new KeyNotFoundException($"Operador com ID {coletaDTO.OperadorId} não encontrado.");
                }
            }

            // Criar coleta
            var coleta = new Coleta
            {
                PontoColetaId = coletaDTO.PontoColetaId,
                OperadorId = coletaDTO.OperadorId,
                DataColeta = coletaDTO.DataColeta ?? DateTime.Now
            };

            // Adicionar materiais com quantidades
            foreach (var materialDTO in coletaDTO.Materiais)
            {
                var material = _materialRepository.GetById(materialDTO.MaterialId);
                if (material == null)
                {
                    throw new KeyNotFoundException($"Material com ID {materialDTO.MaterialId} não encontrado.");
                }

                if (materialDTO.Quantidade <= 0)
                {
                    throw new ArgumentException($"Quantidade do material {material.Nome} deve ser maior que zero.");
                }

                coleta.ColetaMateriais.Add(new ColetaMaterial
                {
                    MaterialId = materialDTO.MaterialId,
                    Quantidade = materialDTO.Quantidade
                });
            }

            _coletaRepository.Add(coleta);

            // Retornar DTO com dados completos
            return ConvertToResponseDTO(_coletaRepository.GetById(coleta.Id)!);
        }

        public ColetaResponseDTO? GetById(int id)
        {
            var coleta = _coletaRepository.GetById(id);
            return coleta != null ? ConvertToResponseDTO(coleta) : null;
        }

        public List<ColetaResponseDTO> GetAll()
        {
            return _coletaRepository.GetAll().Select(ConvertToResponseDTO).ToList();
        }

        public List<ColetaResponseDTO> GetByPontoColeta(int pontoColetaId)
        {
            return _coletaRepository.GetByPontoColeta(pontoColetaId).Select(ConvertToResponseDTO).ToList();
        }

        public List<ColetaResponseDTO> GetByOperador(int operadorId)
        {
            return _coletaRepository.GetByOperador(operadorId).Select(ConvertToResponseDTO).ToList();
        }

        public List<ColetaResponseDTO> GetByDataRange(DateTime dataInicio, DateTime dataFim)
        {
            if (dataInicio > dataFim)
            {
                throw new ArgumentException("Data inicial não pode ser maior que data final.");
            }

            return _coletaRepository.GetByDataRange(dataInicio, dataFim).Select(ConvertToResponseDTO).ToList();
        }

        public List<ColetaResponseDTO> GetByMaterial(int materialId)
        {
            var material = _materialRepository.GetById(materialId);
            if (material == null)
            {
                throw new KeyNotFoundException($"Material com ID {materialId} não encontrado.");
            }

            return _coletaRepository.GetByMaterial(materialId).Select(ConvertToResponseDTO).ToList();
        }

        public List<ColetaResponseDTO> GetColetasRecentes(int quantidade = 10)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(quantidade));
            }

            return _coletaRepository.GetColetasRecentes(quantidade).Select(ConvertToResponseDTO).ToList();
        }

        public ColetaResponseDTO Update(int id, ColetaDTO coletaDTO)
        {
            var coletaExistente = _coletaRepository.GetById(id);
            if (coletaExistente == null)
            {
                throw new KeyNotFoundException($"Coleta com ID {id} não encontrada.");
            }

            // Validar ponto de coleta se alterado
            if (coletaDTO.PontoColetaId.HasValue)
            {
                var pontoColeta = _pontoColetaRepository.GetById(coletaDTO.PontoColetaId.Value);
                if (pontoColeta == null)
                {
                    throw new KeyNotFoundException($"Ponto de coleta com ID {coletaDTO.PontoColetaId} não encontrado.");
                }
            }

            // Validar operador se alterado
            if (coletaDTO.OperadorId.HasValue)
            {
                var operador = _operadorRepository.GetById(coletaDTO.OperadorId.Value);
                if (operador == null)
                {
                    throw new KeyNotFoundException($"Operador com ID {coletaDTO.OperadorId} não encontrado.");
                }
            }

            // Atualizar propriedades básicas
            coletaExistente.PontoColetaId = coletaDTO.PontoColetaId;
            coletaExistente.OperadorId = coletaDTO.OperadorId;
            coletaExistente.DataColeta = coletaDTO.DataColeta;

            // Atualizar materiais e quantidades
            coletaExistente.ColetaMateriais.Clear();
            foreach (var materialDTO in coletaDTO.Materiais)
            {
                var material = _materialRepository.GetById(materialDTO.MaterialId);
                if (material == null)
                {
                    throw new KeyNotFoundException($"Material com ID {materialDTO.MaterialId} não encontrado.");
                }

                if (materialDTO.Quantidade <= 0)
                {
                    throw new ArgumentException($"Quantidade do material {material.Nome} deve ser maior que zero.");
                }

                coletaExistente.ColetaMateriais.Add(new ColetaMaterial
                {
                    ColetaId = id,
                    MaterialId = materialDTO.MaterialId,
                    Quantidade = materialDTO.Quantidade
                });
            }

            _coletaRepository.Update(coletaExistente);
            return ConvertToResponseDTO(_coletaRepository.GetById(id)!);
        }

        public void Delete(int id)
        {
            var coleta = _coletaRepository.GetById(id);
            if (coleta == null)
            {
                throw new KeyNotFoundException($"Coleta com ID {id} não encontrada.");
            }

            _coletaRepository.Delete(id);
        }

        public int GetTotalColetasByOperador(int operadorId)
        {
            return _coletaRepository.GetTotalColetasByOperador(operadorId);
        }

        public decimal GetQuantidadeTotalByMaterial(int materialId)
        {
            return _coletaRepository.GetQuantidadeTotalByMaterial(materialId);
        }

        private ColetaResponseDTO ConvertToResponseDTO(Coleta coleta)
        {
            return new ColetaResponseDTO
            {
                Id = coleta.Id,
                PontoColetaId = coleta.PontoColetaId,
                PontoColetaNome = coleta.PontoColeta?.Nome,
                OperadorId = coleta.OperadorId,
                OperadorNome = coleta.Operador?.Usuario?.Nome,
                DataColeta = coleta.DataColeta,
                Materiais = coleta.ColetaMateriais.Select(cm => new MaterialColetadoDTO
                {
                    MaterialId = cm.MaterialId,
                    Nome = cm.Material?.Nome,
                    UnidadeMedida = cm.Material?.UnidadeMedida,
                    Quantidade = cm.Quantidade
                }).ToList(),
                QuantidadeTotal = coleta.ColetaMateriais.Sum(cm => cm.Quantidade)
            };
        }
    }
}
