using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class RelatorioRepository
    {
        private readonly CycleTechDbContext _context;

        public RelatorioRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(Relatorio relatorio)
        {
            _context.Relatorios.Add(relatorio);
            _context.SaveChanges();
        }

        public Relatorio? GetById(int id)
        {
            return _context.Relatorios
                .Include(r => r.Comunidade)
                    .ThenInclude(c => c!.ListaUsuarios)
                .Include(r => r.Material)
                .Include(r => r.PontoColeta)
                    .ThenInclude(p => p!.Administrador)
                .Include(r => r.ListaColetas)
                    .ThenInclude(c => c.Operador)
                .Include(r => r.ListaColetas)
                    .ThenInclude(c => c.ListaMaterial)
                .FirstOrDefault(r => r.Id == id);
        }

        public List<Relatorio> GetAll()
        {
            return _context.Relatorios
                .Include(r => r.Comunidade)
                .Include(r => r.Material)
                .Include(r => r.PontoColeta)
                .Include(r => r.ListaColetas)
                .ToList();
        }

        public List<Relatorio> GetByComunidade(int comunidadeId)
        {
            return _context.Relatorios
                .Include(r => r.Comunidade)
                .Include(r => r.Material)
                .Include(r => r.PontoColeta)
                .Include(r => r.ListaColetas)
                .Where(r => r.ComunidadeId == comunidadeId)
                .ToList();
        }

        public List<Relatorio> GetByMaterial(int materialId)
        {
            return _context.Relatorios
                .Include(r => r.Comunidade)
                .Include(r => r.Material)
                .Include(r => r.PontoColeta)
                .Include(r => r.ListaColetas)
                .Where(r => r.MaterialId == materialId)
                .ToList();
        }

        public List<Relatorio> GetByPontoColeta(int pontoColetaId)
        {
            return _context.Relatorios
                .Include(r => r.Comunidade)
                .Include(r => r.Material)
                .Include(r => r.PontoColeta)
                .Include(r => r.ListaColetas)
                .Where(r => r.PontoColetaId == pontoColetaId)
                .ToList();
        }

        public List<Relatorio> GetByDataRange(DateTime dataInicio, DateTime dataFim)
        {
            return _context.Relatorios
                .Include(r => r.Comunidade)
                .Include(r => r.Material)
                .Include(r => r.PontoColeta)
                .Include(r => r.ListaColetas)
                .Where(r => r.DataGeracao >= dataInicio && r.DataGeracao <= dataFim)
                .OrderByDescending(r => r.DataGeracao)
                .ToList();
        }

        public List<Relatorio> GetRecentes(int quantidade = 10)
        {
            return _context.Relatorios
                .Include(r => r.Comunidade)
                .Include(r => r.Material)
                .Include(r => r.PontoColeta)
                .Include(r => r.ListaColetas)
                .OrderByDescending(r => r.DataGeracao)
                .Take(quantidade)
                .ToList();
        }

        public void Update(Relatorio relatorio)
        {
            _context.Relatorios.Update(relatorio);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var relatorio = _context.Relatorios.Find(id);
            if (relatorio != null)
            {
                _context.Relatorios.Remove(relatorio);
                _context.SaveChanges();
            }
        }

        public int GetTotalByComunidade(int comunidadeId)
        {
            return _context.Relatorios.Count(r => r.ComunidadeId == comunidadeId);
        }

        public int GetTotalByPontoColeta(int pontoColetaId)
        {
            return _context.Relatorios.Count(r => r.PontoColetaId == pontoColetaId);
        }
    }
}