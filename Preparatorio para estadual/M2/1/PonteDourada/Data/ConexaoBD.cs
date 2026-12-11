using Microsoft.Data.SqlClient;

namespace PonteDourada.Data;

public static class ConexaoBD
{
    private const string ConnectionString = 
        "Server=Matheus;" +
        "Database=Sessao2;" +
        "Integrated Security=True;" +
        "Encrypt=True;" +
        "TrustServerCertificate=True;";

public static SqlConnection CriarConexao()
    {
        return new SqlConnection(ConnectionString);
    }
}