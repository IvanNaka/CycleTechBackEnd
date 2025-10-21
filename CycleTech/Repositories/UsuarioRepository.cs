using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class UsuarioRepository
    {
        private readonly CycleTechDbContext _context;

        public UsuarioRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        public Usuario? GetById(int id)
        {
            return _context.Usuarios.Find(id);
        }

        public Usuario? GetByEmail(string email)
        {
            return _context.Usuarios
                .FirstOrDefault(u => u.Email == email);
        }

        public List<Usuario> GetAll()
        {
            return _context.Usuarios.ToList();
        }

        public List<Usuario> GetActive()
        {
            return _context.Usuarios
                .Where(u => u.Status)
                .ToList();
        }

        public void Update(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();
            }
        }

        public bool EmailExists(string email)
        {
            return _context.Usuarios.Any(u => u.Email == email);
        }

        public bool EmailExistsForOtherUser(string email, int userId)
        {
            return _context.Usuarios.Any(u => u.Email == email && u.Id != userId);
        }
    }
}
