using DapperLibrary.DbContexts;

namespace DapperLibrary.StatementBuilder
{
    public static class StatementBuilderExtensions
    {
        public static IColumnNamesExtractor GetColumnNamesExtractor(this IDapperContext context)
        {
            return ColumnNamesExtractor.Instance;
        }

        public static ICreateStatementHelper GetCreateStatementHelper(this IDapperContext context)
        {
            return new CreateStatementHelper(context);
        }

        public static IMergeCommandBuilder GetMergeCommandBuilder(this IDapperContext context)
        {
            return new MergeCommandBuilder(context);
        }

        public static IParameterBuilder GetParameterBuilder(this IDapperContext context)
        {
            return new ParameterBuilder(context);
        }

    }
}
