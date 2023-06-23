using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace DapperLibrary.Model;

public static class StandardProviders
{
    public const string SqlClient = "SqlClient";
    public const string OleDb = "OleDb";
    public const string Odbc = "Odbc";

}