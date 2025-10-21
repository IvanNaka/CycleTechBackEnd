namespace CycleTechAPI.Models
{
    public class Administrador
    {
        public int Id { get; set; }
        public Usuario? Usuario { get; set; }
        public int? UsuarioId { get; set; }
        public String? Cargo { get; set; }
        public String? Dominio { get; set; }
    }
}
