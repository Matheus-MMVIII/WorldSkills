using System.Xml;
using Microsoft.Data.SqlClient;

namespace Sessao5.Data;

public static class Database
{
    private const string ConnectionString = 
    @"Server=MATHEUS;
    Database=Sessao5;
    Integrated_Security=True;
    TrustServerCertificate=True;";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}