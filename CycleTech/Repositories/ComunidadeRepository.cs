using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class ComunidadeRepository
    {
        private readonly CycleTechDbContext _context;

        public ComunidadeRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(Comunidade comunidade)
        {
            _context.Comunidades.Add(comunidade);
            _context.SaveChanges();
        }

        public Comunidade? GetById(int id)
        {
            return _context.Comunidades
                .Include(c => c.ListaUsuarios)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<Comunidade> GetAll()
        {
            return _context.Comunidades
                .Include(c => c.ListaUsuarios)
                .ToList();
        }

        public List<Comunidade> GetByTipo(string tipo)
        {
            return _context.Comunidades
                .Include(c => c.ListaUsuarios)
                .Where(c => c.Tipo == tipo)
                .ToList();
        }

        public List<Comunidade> GetByLocalizacao(string localizacao)
        {
            return _context.Comunidades
                .Include(c => c.ListaUsuarios)
                .Where(c => c.Localizacao != null && c.Localizacao.Contains(localizacao))
                .ToList();
        }

        public void Update(Comunidade comunidade)
        {
            _context.Comunidades.Update(comunidade);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var comunidade = _context.Comunidades.Find(id);
            if (comunidade != null)
            {
                _context.Comunidades.Remove(comunidade);
                _context.SaveChanges();
            }
        }

        public int GetUsuariosCount(int comunidadeId)
        {
            var comunidade = _context.Comunidades
                .Include(c => c.ListaUsuarios)
                .FirstOrDefault(c => c.Id == comunidadeId);
            
            return comunidade?.ListaUsuarios.Count ?? 0;
        }

        public List<Usuario> GetUsuariosByComunidade(int comunidadeId)
        {
            var comunidade = _context.Comunidades
                .Include(c => c.ListaUsuarios)
                .FirstOrDefault(c => c.Id == comunidadeId);
            
            return comunidade?.ListaUsuarios ?? new List<Usuario>();
        }
    }
}
