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
    /// connection string this schema resolves to.
    /// </summary>
    string[] TableNames { get; }
}