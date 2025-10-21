namespace CycleTechAPI.Models
{
    /// <summary>
    /// Representa a relação entre uma coleta e um material, incluindo a quantidade coletada daquele material específico
    /// </summary>
    public class ColetaMaterial
    {
        public int ColetaId { get; set; }
        public Coleta? Coleta { get; set; }

        public int MaterialId { get; set; }
        public Material? Material { get; set; }

        /// <summary>
        /// Quantidade coletada deste material específico (em kg, litros, etc.)
        /// </summary>
        public decimal Quantidade { get; set; }
    }
}
