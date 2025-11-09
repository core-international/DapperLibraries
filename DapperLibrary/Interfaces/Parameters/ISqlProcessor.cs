using System.Data.Common;

namespace DapperLibrary.Parameters;

public interface ISqlProcessor
{
    (string RewrittenSql, object?[] Parameters) ProcessSql(string sql, DbProviderFactory providerFactory, bool avoidSqlInjection = false);
    (string RewrittenSql, object?[] Parameters) ProcessSql(string sql, string @namespace, bool avoidSqlInjection);
}