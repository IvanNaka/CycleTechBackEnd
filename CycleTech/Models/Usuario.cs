namespace CycleTechAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public String? Email { get; set; }
        public String? Senha { get; set; }
        public String? Nome { get; set; }
        public bool Status { get; set; }
    }
}
