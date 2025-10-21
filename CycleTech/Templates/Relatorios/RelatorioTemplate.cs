using CycleTechAPI.Models;

namespace CycleTechAPI.Templates.Relatorios
{
    public abstract class RelatorioTemplate
    {
        public void GerarRelatorio(int comunidadeId, int materialId, int pontoColetaId)
        {
            var listaColetas = ColetarDados(comunidadeId, materialId, pontoColetaId);
            var relatorio = ProcessarDados(listaColetas);
            Exportar(relatorio);
        }

        protected abstract Coleta[] ColetarDados(int comunidadeId, int materialId, int coletaId);
        protected abstract Relatorio ProcessarDados(Coleta[] listaColetas);
        protected abstract void Exportar(Relatorio relatorio);
    }
}
