namespace DapperLibrary.DbContexts.Schemas;

internal class DatabaseSchema: ISchema
{
    private readonly DapperContext dapperContext;
    private readonly string? connectionStringName;

    public DatabaseSchema(DapperContext dapperContext)
    {
        this.dapperContext = dapperContext;
        ColumnNames = new ColumnNames(dapperContext);
        IdentityColumnIndex = new IdentityColumnIndex(dapperContext);
        IdentityColumn = new IdentityColumn(dapperContext);
        PrimaryKeyColumnNames = new PrimaryKeyColumnNames(dapperContext);
        SchemaTableTypes = new SchemaTableTypes(dapperContext);
        UniqueKeyColumnNames = new UniqueKeyColumnNames(dapperContext);
        AllowDbNull = new AllowDbNull(dapperContext);
        ColumnOrdinal = new ColumnOrdinal(dapperContext);
        ColumnSize = new ColumnSize(dapperContext);
        ColumnType = new ColumnType(dapperContext);
        NumericPrecision = new NumericPrecision(dapperContext);
        NumericScale = new NumericScale(dapperContext);
        ProviderType = new ProviderType(dapperContext);
        IndexNames = new IndexNames(dapperContext);
        ViewColumnNames = new ViewColumnNames(dapperContext);
        IndexColumnNames = new IndexColumnNames(dapperContext);
        ParameterNames = new ParameterNames(dapperContext);
        ParameterTypes = new ParameterTypes(dapperContext);
    }

    public DatabaseSchema(DapperContext dapperContext, string connectionStringName)
    {
        this.dapperContext = dapperContext;
        this.connectionStringName = connectionStringName;
        ColumnNames = new ColumnNames(dapperContext, connectionStringName);
        IdentityColumnIndex = new IdentityColumnIndex(dapperContext, connectionStringName);
        IdentityColumn = new IdentityColumn(dapperContext, connectionStringName);
        PrimaryKeyColumnNames = new PrimaryKeyColumnNames(dapperContext, connectionStringName);
        SchemaTableTypes = new SchemaTableTypes(dapperContext, connectionStringName);
        UniqueKeyColumnNames = new UniqueKeyColumnNames(dapperContext, connectionStringName);
        AllowDbNull = new AllowDbNull(dapperContext, connectionStringName);
        ColumnOrdinal = new ColumnOrdinal(dapperContext, connectionStringName);
        ColumnSize = new ColumnSize(dapperContext, connectionStringName);
        ColumnType = new ColumnType(dapperContext, connectionStringName);
        NumericPrecision = new NumericPrecision(dapperContext, connectionStringName);
        NumericScale = new NumericScale(dapperContext, connectionStringName);
        ProviderType = new ProviderType(dapperContext, connectionStringName);
        IndexNames = new IndexNames(dapperContext, connectionStringName);
        ViewColumnNames = new ViewColumnNames(dapperContext, connectionStringName);
        IndexColumnNames = new IndexColumnNames(dapperContext, connectionStringName);
        ParameterNames = new ParameterNames(dapperContext, connectionStringName);
        ParameterTypes = new ParameterTypes(dapperContext, connectionStringName);
    }

    public ColumnNames ColumnNames { get; }
    public IdentityColumnIndex IdentityColumnIndex { get; }
    public IdentityColumn IdentityColumn { get; }
    public PrimaryKeyColumnNames PrimaryKeyColumnNames { get; }
    public SchemaTableTypes SchemaTableTypes { get; }
    public UniqueKeyColumnNames UniqueKeyColumnNames { get; }
    public AllowDbNull AllowDbNull { get; }
    public ColumnOrdinal ColumnOrdinal { get; }
    public ColumnSize ColumnSize { get; }
    public ColumnType ColumnType { get; }
    public NumericPrecision NumericPrecision { get; }
    public NumericScale NumericScale { get; }
    public ProviderType ProviderType { get; }

    public IndexNames IndexNames { get; }
    public ViewColumnNames ViewColumnNames { get; }
    public IndexColumnNames IndexColumnNames { get; }
    public ParameterNames ParameterNames { get; }
    public ParameterTypes ParameterTypes { get; }

    public string[] TableNames =>
        !string.IsNullOrEmpty(connectionStringName)
            ? dapperContext.DapperSchema.GetTableNames(connectionStringName!)
            : dapperContext.DapperSchema.GetTableNames();

    public string[] ViewNames =>
        !string.IsNullOrEmpty(connectionStringName)
            ? dapperContext.DapperSchema.GetViewNames(connectionStringName!)
            : dapperContext.DapperSchema.GetViewNames();

    public string[] ProcedureNames =>
        !string.IsNullOrEmpty(connectionStringName)
            ? dapperContext.DapperSchema.GetProcedureNames(connectionStringName!)
            : dapperContext.DapperSchema.GetProcedureNames();
}