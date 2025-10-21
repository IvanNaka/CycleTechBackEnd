namespace CycleTechAPI.Models
{
    public class Coleta
    {
        public int Id { get; set; }
        public PontoColeta? PontoColeta { get; set; }
        public int? PontoColetaId { get; set; }
        public Operador? Operador { get; set; }
        public int? OperadorId { get; set; }
        
        /// <summary>
        /// Lista de materiais coletados com suas respectivas quantidades
        /// </summary>
        public List<ColetaMaterial> ColetaMateriais { get; set; } = new List<ColetaMaterial>();
        
        /// <summary>
        /// Navegação para acessar apenas os materiais (sem quantidade)
        /// </summary>
        public List<Material> ListaMaterial { get; set; } = new List<Material>();
        
        public DateTime? DataColeta { get; set; }
    }
}
