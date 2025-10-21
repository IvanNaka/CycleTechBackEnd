namespace CycleTechAPI.Models
{
    public class Comunidade
    {
        public int Id { get; set; }
        public List<Usuario> ListaUsuarios { get; set; } = new List<Usuario>();
        public String? Tipo { get; set; }
        public String? Localizacao { get; set; }
    }
}
