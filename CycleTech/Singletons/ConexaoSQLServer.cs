using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace CycleTechAPI.Singletons
{
    public class ConexaoSQLServer
    {
        private static ConexaoSQLServer _instancia;
        private static readonly object _lock = new object();
        private SqlConnection _conexao;
        private static readonly IConfiguration _configuration;

        private ConexaoSQLServer(IConfiguration configuration)
        {
            _conexao = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        public static ConexaoSQLServer Instancia
        {
            get
            {
                lock (_lock)
                {
                    if (_instancia == null)
                        _instancia = new ConexaoSQLServer(_configuration);

                    return _instancia;
                }
            }
        }

        public SqlConnection GetConexao()
        {
            if (_conexao.State == System.Data.ConnectionState.Closed ||
                _conexao.State == System.Data.ConnectionState.Broken)
            {
                _conexao.Open();
            }

            return _conexao;
        }
    }
}
