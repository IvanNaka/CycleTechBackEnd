namespace CycleTechAPI.Models
{
    public class Relatorio
    {
        public int Id { get; set; }
        public int? ComunidadeId { get; set; }
        public Comunidade? Comunidade { get; set; }
        public int? MaterialId { get; set; }
        public Material? Material { get; set; }
        public int PontoColetaId { get; set; }
        public PontoColeta? PontoColeta { get; set; }
        public List<Coleta> ListaColetas { get; set; } = new List<Coleta>();
        public DateTime DataGeracao { get; set; }
        public string? Titulo { get; set; }
        public string? Conteudo { get; set; }
    }
}
