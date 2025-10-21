namespace CycleTechAPI.DTOs
{
    /// <summary>
    /// DTO para criar/atualizar coleta com quantidades específicas por material
    /// </summary>
    public class ColetaDTO
    {
        public int? PontoColetaId { get; set; }
        public int? OperadorId { get; set; }
        public DateTime? DataColeta { get; set; }
        public List<MaterialQuantidadeDTO> Materiais { get; set; } = new List<MaterialQuantidadeDTO>();
    }

    /// <summary>
    /// DTO que representa um material com sua quantidade na coleta
    /// </summary>
    public class MaterialQuantidadeDTO
    {
        public int MaterialId { get; set; }
        public decimal Quantidade { get; set; }
    }

    /// <summary>
    /// DTO para resposta com informações completas da coleta
    /// </summary>
    public class ColetaResponseDTO
    {
        public int Id { get; set; }
        public int? PontoColetaId { get; set; }
        public string? PontoColetaNome { get; set; }
        public int? OperadorId { get; set; }
        public string? OperadorNome { get; set; }
        public DateTime? DataColeta { get; set; }
        public List<MaterialColetadoDTO> Materiais { get; set; } = new List<MaterialColetadoDTO>();
        public decimal QuantidadeTotal { get; set; }
    }

    /// <summary>
    /// DTO que representa um material coletado com detalhes
    /// </summary>
    public class MaterialColetadoDTO
    {
        public int MaterialId { get; set; }
        public string? Nome { get; set; }
        public string? UnidadeMedida { get; set; }
        public decimal Quantidade { get; set; }
    }
}
