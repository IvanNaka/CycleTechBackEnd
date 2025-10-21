using CycleTechAPI.Models;
using CycleTechAPI.Singletons;
using Microsoft.EntityFrameworkCore;

namespace CycleTechAPI.Repositories
{
    public class PontoColetaRepository
    {
        private readonly CycleTechDbContext _context;

        public PontoColetaRepository(CycleTechDbContext context)
        {
            _context = context;
        }

        public void Add(PontoColeta pontoColeta)
        {
            _context.PontosColeta.Add(pontoColeta);
            _context.SaveChanges();
        }

        public PontoColeta? GetById(int id)
        {
            return _context.PontosColeta
                .Include(p => p.Administrador)
                    .ThenInclude(a => a!.Usuario)
                .FirstOrDefault(p => p.Id == id);
        }

        public PontoColeta? GetByNome(string nome)
        {
            return _context.PontosColeta
                .Include(p => p.Administrador)
                    .ThenInclude(a => a!.Usuario)
                .FirstOrDefault(p => p.Nome == nome);
        }

        public List<PontoColeta> GetAll()
        {
            return _context.PontosColeta
                .Include(p => p.Administrador)
                    .ThenInclude(a => a!.Usuario)
                .ToList();
        }

        public List<PontoColeta> GetAtivos()
        {
            return _context.PontosColeta
                .Include(p => p.Administrador)
                    .ThenInclude(a => a!.Usuario)
                .Where(p => p.Status == true)
                .ToList();
        }

        public List<PontoColeta> GetInativos()
        {
            return _context.PontosColeta
                .Include(p => p.Administrador)
                    .ThenInclude(a => a!.Usuario)
                .Where(p => p.Status == false || p.Status == null)
                .ToList();
        }

        public List<PontoColeta> GetByAdministrador(int administradorId)
        {
            return _context.PontosColeta
                .Include(p => p.Administrador)
                    .ThenInclude(a => a!.Usuario)
                .Where(p => p.AdministradorId == administradorId)
                .ToList();
        }

        public List<PontoColeta> Search(string termo)
        {
            return _context.PontosColeta
                .Include(p => p.Administrador)
                    .ThenInclude(a => a!.Usuario)
                .Where(p => p.Nome != null && p.Nome.Contains(termo) ||
                           p.Endereco != null && p.Endereco.Contains(termo))
                .ToList();
        }

        public void Update(PontoColeta pontoColeta)
        {
            _context.PontosColeta.Update(pontoColeta);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var pontoColeta = _context.PontosColeta.Find(id);
            if (pontoColeta != null)
            {
                _context.PontosColeta.Remove(pontoColeta);
                _context.SaveChanges();
            }
        }

        public int GetTotalAtivos()
        {
            return _context.PontosColeta.Count(p => p.Status == true);
        }

        public int GetTotalInativos()
        {
            return _context.PontosColeta.Count(p => p.Status == false || p.Status == null);
        }

        public bool NomeExists(string nome)
        {
            return _context.PontosColeta.Any(p => p.Nome == nome);
        }

        public bool NomeExistsForOther(string nome, int pontoColetaId)
        {
            return _context.PontosColeta.Any(p => p.Nome == nome && p.Id != pontoColetaId);
        }
    }
}

