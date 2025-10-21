namespace CycleTechAPI.Models
{
    public class PontoColeta
    {
        public int Id { get; set; }
        public String? Nome { get; set; }
        public String? Endereco { get; set; }
        public Administrador? Administrador { get; set; }
        public int? AdministradorId { get; set; }
        public bool? Status { get; set; }
    }
}
