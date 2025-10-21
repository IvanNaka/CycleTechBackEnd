using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class MaterialRepository
    {
        private readonly CycleTechDbContext _context;

        public MaterialRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(Material material)
        {
            _context.Materiais.Add(material);
            _context.SaveChanges();
        }

        public Material? GetById(int id)
        {
            return _context.Materiais.Find(id);
        }

        public Material? GetByNome(string nome)
        {
            return _context.Materiais
                .FirstOrDefault(m => m.Nome == nome);
        }

        public List<Material> GetAll()
        {
            return _context.Materiais.ToList();
        }

        public List<Material> GetByUnidadeMedida(string unidadeMedida)
        {
            return _context.Materiais
                .Where(m => m.UnidadeMedida == unidadeMedida)
                .ToList();
        }

        public List<Material> Search(string termo)
        {
            return _context.Materiais
                .Where(m => m.Nome != null && m.Nome.Contains(termo) ||
                           m.Descricao != null && m.Descricao.Contains(termo))
                .ToList();
        }

        public void Update(Material material)
        {
            _context.Materiais.Update(material);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var material = _context.Materiais.Find(id);
            if (material != null)
            {
                _context.Materiais.Remove(material);
                _context.SaveChanges();
            }
        }

        public bool NomeExists(string nome)
        {
            return _context.Materiais.Any(m => m.Nome == nome);
        }

        public bool NomeExistsForOther(string nome, int materialId)
        {
            return _context.Materiais.Any(m => m.Nome == nome && m.Id != materialId);
        }
    }
}
