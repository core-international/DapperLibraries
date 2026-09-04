using System;
using System.Data;
using System.Linq;
using DapperLibrary.DbContexts.Model;

namespace DapperLibrary.DbContexts.Schemas;

internal partial class DapperSchema
{
    public string[] GetViewNames(string connectionStringName)
    {
        return GetCachedListing(connectionStringName, "ViewNames", () =>
        {
            var views = GetMetadataCollection(connectionStringName, "Views");
            var nameIndex = FindColumnIndex(LowerCaseColumnNames(views),
                new[] { "view", "name" }, new[] { "table", "name" }, new[] { "object", "name" },
                new[] { "name" });

            return nameIndex == -1
                ? EmptyNames
                : DistinctNamesIn(views.Rows.Cast<DataRow>(), nameIndex);
        }) ?? EmptyNames;
    }

    public string[] GetProcedureNames(string connectionStringName)
    {
        return GetCachedListing(connectionStringName, "ProcedureNames", () =>
        {
            var procedures = GetMetadataCollection(connectionStringName, "Procedures");
            var columns = LowerCaseColumnNames(procedures);
            var nameIndex = FindColumnIndex(columns,
                new[] { "routine", "name" }, new[] { "procedure", "name" },
                new[] { "specific", "name" }, new[] { "object", "name" }, new[] { "name" });
            if (nameIndex == -1)
            {
                return EmptyNames;
            }

            // SQL Server lists functions in the same collection as procedures, the way it lists
            // views alongside tables. Drop them for the same reason TableNames drops views.
            var typeIndex = FindColumnIndex(columns,
                new[] { "routine", "type" }, new[] { "object", "type" }, new[] { "type" });

            return DistinctNamesIn(
                procedures.Rows.Cast<DataRow>().Where(row => !IsOfKind(row, typeIndex, "function")),
                nameIndex);
        }) ?? EmptyNames;
    }

    public string[] GetIndexNames(string connectionStringName, string? tableName)
    {
        return GetCachedListing(connectionStringName, $"{tableName}_IndexNames", () =>
        {
            var indexes = GetMetadataCollection(connectionStringName, "Indexes");
            var columns = LowerCaseColumnNames(indexes);
            var nameIndex = FindColumnIndex(columns, new[] { "index", "name" }, new[] { "name" });
            var tableIndex = FindColumnIndex(columns, new[] { "table", "name" });
            if (nameIndex == -1 || !CanFilter(tableIndex, tableName))
            {
                return EmptyNames;
            }

            return DistinctNamesIn(
                indexes.Rows.Cast<DataRow>().Where(row => RowMatches(row, tableIndex, tableName)),
                nameIndex);
        }) ?? EmptyNames;
    }

    public string[] GetViewColumnNames(string connectionStringName, string? viewName)
    {
        return GetCachedListing(connectionStringName, $"{viewName}_ViewColumnNames", () =>
        {
            // The columns a view exposes are the fields a reader reports for it. Neither of the two
            // obvious alternatives is right: the providers' ViewColumns collections describe
            // something else - SQL Server fills it from VIEW_COLUMN_USAGE, so it names the
            // base-table columns a view depends on rather than the columns the view declares - and
            // the shared GetSchemaTable path asks for CommandBehavior.KeyInfo, which makes SQLite
            // append the underlying table's key column to a view that does not select it.
            var commandText =
                $"select * from {dapperContext.DatabaseModel.EncloseInIdentifiers(viewName)} where 0=1";
            using var dataReader =
                dapperContext.ConnectionOperations.GetDataReader(connectionStringName, commandText);
            if (dataReader == null)
            {
                return EmptyNames;
            }

            var names = new string[dataReader.FieldCount];
            for (var index = 0; index < names.Length; index++)
            {
                names[index] = dataReader.GetName(index);
            }

            return names;
        }) ?? EmptyNames;
    }

    public string[] GetIndexColumnNames(string connectionStringName, string? tableName, string? indexName)
    {
        return GetCachedListing(connectionStringName, $"{tableName}_{indexName}_IndexColumnNames", () =>
        {
            var indexColumns = GetMetadataCollection(connectionStringName, "IndexColumns");
            var columns = LowerCaseColumnNames(indexColumns);
            var nameIndex = FindColumnIndex(columns, new[] { "column", "name" });
            var indexIndex = FindColumnIndex(columns, new[] { "index", "name" });
            var tableIndex = FindColumnIndex(columns, new[] { "table", "name" });
            if (nameIndex == -1 || !CanFilter(indexIndex, indexName) || !CanFilter(tableIndex, tableName))
            {
                return EmptyNames;
            }

            var rows = indexColumns.Rows.Cast<DataRow>()
                .Where(row => RowMatches(row, indexIndex, indexName))
                .Where(row => RowMatches(row, tableIndex, tableName))
                .ToArray();

            // An index name is only unique per table on MySQL and SQLite, so when the caller named
            // an index but no table, keep the first matching index rather than merging the columns
            // of every same-named index in the database.
            if (tableName.IsNullOrWhiteSpace() && tableIndex != -1 && rows.Length > 0)
            {
                var owningTable = Convert.ToString(rows[0].GetValue(tableIndex));
                rows = rows.Where(row => RowMatches(row, tableIndex, owningTable)).ToArray();
            }

            return NamesIn(OrderedByOrdinal(rows, indexColumns), nameIndex);
        }) ?? EmptyNames;
    }

    public string[] GetProcedureParameterNames(string connectionStringName, string? procedureName)
    {
        return GetCachedListing(connectionStringName, $"{procedureName}_ParameterNames", () =>
        {
            var rows = GetProcedureParameterRows(connectionStringName, procedureName, out _,
                out var nameIndex);

            return nameIndex == -1 ? EmptyNames : NamesIn(rows, nameIndex);
        }) ?? EmptyNames;
    }

    public Type[] GetProcedureParameterTypes(string connectionStringName, string? procedureName)
    {
        return GetCachedListing(connectionStringName, $"{procedureName}_ParameterTypes", () =>
        {
            var rows = GetProcedureParameterRows(connectionStringName, procedureName, out var parameters,
                out _);
            var typeIndex = FindColumnIndex(LowerCaseColumnNames(parameters),
                new[] { "data", "type" }, new[] { "parameter", "type" }, new[] { "type" });
            if (typeIndex == -1)
            {
                return new Type[0];
            }

            var types = dapperContext.DatabaseModel.Types;
            return rows.Select(row => MapToClrType(row.GetValue(typeIndex), types)).ToArray();
        }) ?? new Type[0];
    }

    /// <summary>
    /// The row selection shared by <see cref="GetProcedureParameterNames"/> and
    /// <see cref="GetProcedureParameterTypes"/>. Both project from the same rows in the same order,
    /// which is what lets a caller read the two arrays position by position.
    /// </summary>
    private DataRow[] GetProcedureParameterRows(string connectionStringName, string? procedureName,
        out DataTable parameters, out int nameIndex)
    {
        parameters = GetMetadataCollection(connectionStringName,
            "ProcedureParameters", "Procedure Parameters", "Arguments");
        var columns = LowerCaseColumnNames(parameters);
        var parameterIndex = FindColumnIndex(columns,
            new[] { "parameter", "name" }, new[] { "argument", "name" }, new[] { "column", "name" });
        var procedureIndex = FindColumnIndex(columns,
            new[] { "specific", "name" }, new[] { "procedure", "name" }, new[] { "routine", "name" },
            new[] { "object", "name" });
        nameIndex = parameterIndex;
        if (parameterIndex == -1 || !CanFilter(procedureIndex, procedureName))
        {
            return new DataRow[0];
        }

        var rows = parameters.Rows.Cast<DataRow>()
            .Where(row => RowMatches(row, procedureIndex, procedureName))
            .Where(row => !(Convert.ToString(row.GetValue(parameterIndex)) ?? string.Empty).IsNullOrWhiteSpace());

        return OrderedByOrdinal(rows, parameters);
    }
}
