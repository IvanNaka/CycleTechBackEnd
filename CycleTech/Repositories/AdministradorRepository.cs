using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class AdministradorRepository
    {
        private readonly CycleTechDbContext _context;

        public AdministradorRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(Administrador administrador)
        {
            _context.Administradores.Add(administrador);
            _context.SaveChanges();
        }

        public Administrador? GetById(int id)
        {
            return _context.Administradores
                .Include(a => a.Usuario)
                .FirstOrDefault(a => a.Id == id);
        }

        public Administrador? GetByUsuarioId(int usuarioId)
        {
            return _context.Administradores
                .Include(a => a.Usuario)
                .FirstOrDefault(a => a.UsuarioId == usuarioId);
        }

        public List<Administrador> GetAll()
        {
            return _context.Administradores
                .Include(a => a.Usuario)
                .ToList();
        }

        public List<Administrador> GetByDominio(string dominio)
        {
            return _context.Administradores
                .Include(a => a.Usuario)
                .Where(a => a.Dominio == dominio)
                .ToList();
        }

        public void Update(Administrador administrador)
        {
            _context.Administradores.Update(administrador);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var administrador = _context.Administradores.Find(id);
            if (administrador != null)
            {
                _context.Administradores.Remove(administrador);
                _context.SaveChanges();
            }
        }

        public bool UsuarioIsAdministrador(int usuarioId)
        {
            return _context.Administradores.Any(a => a.UsuarioId == usuarioId);
        }
    }
}
