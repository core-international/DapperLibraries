using System.Data;
using System.Threading.Tasks;
using DapperLibrary.Progress;

namespace DapperLibrary.DbContexts;

public static partial class CreateOrEmptyTableExtension
{
    extension(IDapperContext context)
    {
        public void CreateOrEmptyTable(DataTable? dataTable, int primaryKeySize,
            bool emptyTable)
        {
            context[context.ConnectionStringToRead].CreateOrEmptyTable(dataTable,
                primaryKeySize, emptyTable);
        }

        public bool CreateOrEmptyTable(DataTable? dataTable, int primaryKeySize,
            bool emptyTable, IProgressNotifier? progressNotifier)
        {
            return context[context.ConnectionStringToRead]
                .CreateOrEmptyTable(dataTable, primaryKeySize, emptyTable);
        }

        public bool CreateOrEmptyTable(DataTable? dataTable, int primaryKeySize,
            bool emptyTable, string where, object?[] values,
            IProgressNotifier? progressNotifier = null)
        {
            return context[context.ConnectionStringToRead].CreateOrEmptyTable(
                dataTable, primaryKeySize, emptyTable, where, values, progressNotifier);
        }

        public Task CreateOrEmptyTableAsync(DataTable? dataTable, int primaryKeySize,
            bool emptyTable, IProgressNotifier? progressNotifier = null)
        {
            return context[context.ConnectionStringToRead]
                .CreateOrEmptyTableAsync(dataTable, primaryKeySize, emptyTable, progressNotifier);
        }

        public Task<bool> CreateOrEmptyTableAsync(DataTable? dataTable, int primaryKeySize,
            bool emptyTable, string where, object?[] values,
            IProgressNotifier? progressNotifier = null)
        {
            return context[context.ConnectionStringToRead].CreateOrEmptyTableAsync(
                dataTable, primaryKeySize, emptyTable, where, values);
        }
    }
}