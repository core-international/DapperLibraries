using DapperLibrary.DbContexts.CustomConnections;

namespace DapperLibrary.DbContexts;

public interface ISchema
{
    ColumnNames ColumnNames { get; }
    IdentityColumnIndex IdentityColumnIndex { get; }
    IdentityColumn IdentityColumn { get; }
    PrimaryKeyColumnNames PrimaryKeyColumnNames { get; }
    SchemaTableTypes SchemaTableTypes { get; }
    UniqueKeyColumnNames UniqueKeyColumnNames { get; }
    AllowDbNull AllowDbNull { get; }
    ColumnOrdinal ColumnOrdinal { get; }
    ColumnSize ColumnSize { get; }
    ColumnType ColumnType { get; }
    NumericPrecision NumericPrecision { get; }
    NumericScale NumericScale { get; }
    ProviderType ProviderType { get; }

    /// <summary>
    /// The names of the tables of the database the schema is bound to, read through the
    /// connection string this schema resolves to. Views are not included.
    /// </summary>
    string[] TableNames { get; }

    /// <summary>
    /// The names of the views of the database the schema is bound to.
    /// </summary>
    string[] ViewNames { get; }

    /// <summary>
    /// The names of the stored procedures of the database the schema is bound to. Functions are
    /// not included, and an engine without stored procedures reports none.
    /// </summary>
    string[] ProcedureNames { get; }

    /// <summary>
    /// The indexes of a table: <c>IndexNames["Orders"]</c>.
    /// </summary>
    IndexNames IndexNames { get; }

    /// <summary>
    /// The columns a view exposes: <c>ViewColumnNames["vOrders"]</c> - the columns the view
    /// declares, not the base-table columns it is built from.
    /// </summary>
    ViewColumnNames ViewColumnNames { get; }

    /// <summary>
    /// The columns an index is built on: <c>IndexColumnNames["IX_Date"]</c>, or
    /// <c>IndexColumnNames["Orders", "IX_Date"]</c> where index names repeat across tables.
    /// </summary>
    IndexColumnNames IndexColumnNames { get; }

    /// <summary>
    /// The parameters of a stored procedure: <c>ParameterNames["spGetOrders"]</c>.
    /// </summary>
    ParameterNames ParameterNames { get; }

    /// <summary>
    /// The CLR types of a stored procedure's parameters, position-aligned with
    /// <see cref="ParameterNames"/>: <c>ParameterTypes["spGetOrders"]</c>.
    /// </summary>
    ParameterTypes ParameterTypes { get; }
}