using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class OperadorRepository
    {
        private readonly CycleTechDbContext _context;

        public OperadorRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(Operador operador)
        {
            _context.Operadores.Add(operador);
            _context.SaveChanges();
        }

        public Operador? GetById(int id)
        {
            return _context.Operadores
                .Include(o => o.Usuario)
                .FirstOrDefault(o => o.Id == id);
        }

        public Operador? GetByUsuarioId(int usuarioId)
        {
            return _context.Operadores
                .Include(o => o.Usuario)
                .FirstOrDefault(o => o.UsuarioId == usuarioId);
        }

        public List<Operador> GetAll()
        {
            return _context.Operadores
                .Include(o => o.Usuario)
                .ToList();
        }

        public List<Operador> GetByEmpresa(string empresa)
        {
            return _context.Operadores
                .Include(o => o.Usuario)
                .Where(o => o.Empresa == empresa)
                .ToList();
        }

        public void Update(Operador operador)
        {
            _context.Operadores.Update(operador);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var operador = _context.Operadores.Find(id);
            if (operador != null)
            {
                _context.Operadores.Remove(operador);
                _context.SaveChanges();
            }
        }

        public bool UsuarioIsOperador(int usuarioId)
        {
            return _context.Operadores.Any(o => o.UsuarioId == usuarioId);
        }
    }
}
