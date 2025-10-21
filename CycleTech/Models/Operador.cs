namespace CycleTechAPI.Models
{
    public class Operador
    {
        public int Id { get; set; }
        public Usuario? Usuario { get; set; }
        public int? UsuarioId { get; set; }
        public String? Empresa { get; set; }
        public String? Equipe { get; set; }
    }
}
