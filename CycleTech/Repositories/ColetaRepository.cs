using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class ColetaRepository
    {
        private readonly CycleTechDbContext _context;

        public ColetaRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(Coleta coleta)
        {
            _context.Coletas.Add(coleta);
            _context.SaveChanges();
        }

        public Coleta? GetById(int id)
        {
            return _context.Coletas
                .Include(c => c.PontoColeta)
                .Include(c => c.Operador)
                    .ThenInclude(o => o!.Usuario)
                .Include(c => c.ColetaMateriais)
                    .ThenInclude(cm => cm.Material)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<Coleta> GetAll()
        {
            return _context.Coletas
                .Include(c => c.PontoColeta)
                .Include(c => c.Operador)
                    .ThenInclude(o => o!.Usuario)
                .Include(c => c.ColetaMateriais)
                    .ThenInclude(cm => cm.Material)
                .ToList();
        }

        public List<Coleta> GetByPontoColeta(int pontoColetaId)
        {
            return _context.Coletas
                .Include(c => c.PontoColeta)
                .Include(c => c.Operador)
                    .ThenInclude(o => o!.Usuario)
                .Include(c => c.ColetaMateriais)
                    .ThenInclude(cm => cm.Material)
                .Where(c => c.PontoColetaId == pontoColetaId)
                .ToList();
        }

        public List<Coleta> GetByOperador(int operadorId)
        {
            return _context.Coletas
                .Include(c => c.PontoColeta)
                .Include(c => c.Operador)
                    .ThenInclude(o => o!.Usuario)
                .Include(c => c.ColetaMateriais)
                    .ThenInclude(cm => cm.Material)
                .Where(c => c.OperadorId == operadorId)
                .ToList();
        }

        public List<Coleta> GetByDataRange(DateTime dataInicio, DateTime dataFim)
        {
            return _context.Coletas
                .Include(c => c.PontoColeta)
                .Include(c => c.Operador)
                    .ThenInclude(o => o!.Usuario)
                .Include(c => c.ColetaMateriais)
                    .ThenInclude(cm => cm.Material)
                .Where(c => c.DataColeta >= dataInicio && c.DataColeta <= dataFim)
                .OrderByDescending(c => c.DataColeta)
                .ToList();
        }

        public List<Coleta> GetByMaterial(int materialId)
        {
            return _context.Coletas
                .Include(c => c.PontoColeta)
                .Include(c => c.Operador)
                    .ThenInclude(o => o!.Usuario)
                .Include(c => c.ColetaMateriais)
                    .ThenInclude(cm => cm.Material)
                .Where(c => c.ColetaMateriais.Any(cm => cm.MaterialId == materialId))
                .ToList();
        }

        public void Update(Coleta coleta)
        {
            _context.Coletas.Update(coleta);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var coleta = _context.Coletas.Find(id);
            if (coleta != null)
            {
                _context.Coletas.Remove(coleta);
                _context.SaveChanges();
            }
        }

        public int GetTotalColetasByOperador(int operadorId)
        {
            return _context.Coletas.Count(c => c.OperadorId == operadorId);
        }

        public decimal GetQuantidadeTotalByMaterial(int materialId)
        {
            return _context.ColetaMateriais
                .Where(cm => cm.MaterialId == materialId)
                .Sum(cm => cm.Quantidade);
        }

        public List<Coleta> GetColetasRecentes(int quantidade = 10)
        {
            return _context.Coletas
                .Include(c => c.PontoColeta)
                .Include(c => c.Operador)
                    .ThenInclude(o => o!.Usuario)
                .Include(c => c.ColetaMateriais)
                    .ThenInclude(cm => cm.Material)
                .OrderByDescending(c => c.DataColeta)
                .Take(quantidade)
                .ToList();
        }
    }
}

