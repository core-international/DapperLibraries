using System;

namespace DapperLibrary.DbContexts
{
    public class ProviderType
    {
        private readonly DapperContext _dapperContext;
        private readonly string? _connectionStringName;

        public ProviderType(DapperContext dapperContext)
        {
            _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
        }

        public ProviderType(DapperContext dapperContext, string connectionStringName)
        {
            _dapperContext = dapperContext ?? throw new ArgumentNullException(nameof(dapperContext));
            _connectionStringName = connectionStringName;
        }

        public Enum this[string tableName, string columnName] =>
            !string.IsNullOrEmpty(_connectionStringName)
                ? _dapperContext.DapperSchema.GetProviderType(_connectionStringName, tableName, columnName)
                : _dapperContext.DapperSchema.GetProviderType(tableName, columnName);

        public Enum this[string tableName, int index] =>
            !string.IsNullOrEmpty(_connectionStringName)
                ? _dapperContext.DapperSchema.GetProviderType(_connectionStringName, tableName, index)
                : _dapperContext.DapperSchema.GetProviderType(tableName, index);
    }
}
