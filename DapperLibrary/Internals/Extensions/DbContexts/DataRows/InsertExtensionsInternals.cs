using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts.DataRows;

internal static class InsertExtensionsInternals
{
    extension(IDapperContext context)
    {
        public (string? statement, object[]) ToInsertStatement(DataRow row, string? statement,
            string? tableName)
        {
            if (row == null)
                throw new ArgumentNullException(nameof(row));

            if (row.Table == null)
                throw new ArgumentException("DataRow must belong to a DataTable.");

            tableName ??= row.Table.TableName;
            if (tableName.IsNullOrWhiteSpace())
                throw new ArgumentException("Table name is required (either from DataTable.TableName or " +
                                            "parameter).");

            var columns = row.Table.Columns.Cast<DataColumn>().Where(c =>
                ((DapperContext)context).DapperSchema.GetIdentityColumn(tableName) != c.ColumnName).ToArray();
            statement = string.IsNullOrEmpty(statement) ? context.CreateStatement(tableName, 
                columns) : statement;
            return (statement, columns.Select(c => row[c]).ToArray());
        }

        private string CreateStatement(string tableName, DataColumn[] columns)
        {
            var columnNames = string.Join(", ", columns.Select(c => 
                $"{context.DatabaseModel.EncloseInIdentifiers(c.ColumnName)}").ToArray());
            var values = string.Empty;
            for (var i = 0; i < columns.Length; i++)
            {
                if (!string.IsNullOrEmpty(values))
                {
                    values += ", ";
                }
                values += $"{{{i}}}";
            }

            var statement = $"INSERT INTO {context.DatabaseModel.EncloseInIdentifiers(tableName)} ({columnNames}) " +
                            $"VALUES ({values});";
            return statement;
        }
    }
}