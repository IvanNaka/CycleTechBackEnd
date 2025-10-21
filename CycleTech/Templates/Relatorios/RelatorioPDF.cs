using CycleTechAPI.Models;
using CycleTechAPI.Repositories;
using System.Text;

namespace CycleTechAPI.Templates.Relatorios
{
    public class RelatorioPDF : RelatorioTemplate
    {
        private readonly RelatorioRepository _relatorioRepository;

        public RelatorioPDF(RelatorioRepository relatorioRepository)
        {
            _relatorioRepository = relatorioRepository;
        }

        protected override Coleta[] ColetarDados(int comunidadeId, int materialId, int pontoColetaId)
        {
            var relatorios = _relatorioRepository.GetAll();
            var relatorio = relatorios.FirstOrDefault(r =>
                r.ComunidadeId == comunidadeId &&
                r.MaterialId == materialId &&
                r.PontoColetaId == pontoColetaId);

            return relatorio?.ListaColetas?.ToArray() ?? Array.Empty<Coleta>();
        }

        protected override Relatorio ProcessarDados(Coleta[] listaColetas)
        {
            var relatorio = new Relatorio
            {
                ListaColetas = listaColetas.ToList(),
                DataGeracao = DateTime.Now,
                Titulo = "Relatório PDF",
                Conteudo = GerarConteudo(listaColetas)
            };
            return relatorio;
        }

        protected override void Exportar(Relatorio relatorio)
        {
            var fileName = $"Relatorio_{DateTime.Now:yyyyMMddHHmmss}.txt";
            File.WriteAllText(fileName, relatorio.Conteudo ?? "Relatório sem conteúdo.");
        }

        private string GerarConteudo(Coleta[] coletas)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Relatório de Coletas");
            sb.AppendLine($"Data de Geração: {DateTime.Now}");
            sb.AppendLine($"Total de Coletas: {coletas.Length}");
            sb.AppendLine();

            foreach (var coleta in coletas)
            {
                sb.AppendLine($"Coleta ID: {coleta.Id}");
                sb.AppendLine($"Ponto de Coleta: {coleta.PontoColeta?.Nome}");
                sb.AppendLine($"Operador: {coleta.Operador?.Usuario?.Nome}");
                sb.AppendLine($"Data: {coleta.DataColeta}");
                sb.AppendLine("Materiais Coletados:");
                
                foreach (var cm in coleta.ColetaMateriais)
                {
                    sb.AppendLine($"  - {cm.Material?.Nome}: {cm.Quantidade} {cm.Material?.UnidadeMedida}");
                }
                
                sb.AppendLine($"Quantidade Total: {coleta.ColetaMateriais.Sum(cm => cm.Quantidade)}");
                sb.AppendLine("---");
            }

            return sb.ToString();
        }
    }
}