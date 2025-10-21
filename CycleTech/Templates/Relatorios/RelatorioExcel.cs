using CycleTechAPI.Models;
using CycleTechAPI.Repositories;
using System.Text;

namespace CycleTechAPI.Templates.Relatorios
{
    public class RelatorioExcel : RelatorioTemplate
    {
        private readonly RelatorioRepository _relatorioRepository;

        public RelatorioExcel(RelatorioRepository relatorioRepository)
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
                Titulo = "Relatório Excel",
                Conteudo = GerarConteudoCSV(listaColetas)
            };
            return relatorio;
        }

        protected override void Exportar(Relatorio relatorio)
        {
            var fileName = $"Relatorio_{DateTime.Now:yyyyMMddHHmmss}.csv";
            File.WriteAllText(fileName, relatorio.Conteudo ?? "Relatório sem conteúdo.");
        }

        private string GerarConteudoCSV(Coleta[] coletas)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Coleta Id,Ponto de Coleta,Operador,Material,Quantidade,Unidade,Data");

            foreach (var coleta in coletas)
            {
                foreach (var cm in coleta.ColetaMateriais)
                {
                    sb.AppendLine($"{coleta.Id}," +
                                  $"\"{coleta.PontoColeta?.Nome}\"," +
                                  $"\"{coleta.Operador?.Usuario?.Nome}\"," +
                                  $"\"{cm.Material?.Nome}\"," +
                                  $"{cm.Quantidade}," +
                                  $"\"{cm.Material?.UnidadeMedida}\"," +
                                  $"{coleta.DataColeta}");
                }
            }

            return sb.ToString();
        }
    }
}