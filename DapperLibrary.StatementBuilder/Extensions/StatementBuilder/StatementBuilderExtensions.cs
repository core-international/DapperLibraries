using DapperLibrary.DataAccess.StatementBuilder;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.DataAccess.StatementBuilder;

namespace DapperLibrary.Extensions.StatementBuilder
{
    public static class StatementBuilderExtensions
    {
        public static IColumnNamesExtractor GetColumnNamesExtractor(this DapperContext context)
        {
            return ColumnNamesExtractor.Instance;
        }

        public static ICreateStatementHelper GetCreateStatementHelper(this DapperContext context)
        {
            return new CreateStatementHelper(context);
        }

        public static IMergeCommandBuilder GetMergeCommandBuilder(this DapperContext context)
        {
            return new MergeCommandBuilder(context);
        }

        public static IParameterBuilder GetParameterBuilder(this DapperContext context)
        {
            return new ParameterBuilder(context);
        }

    }
}
