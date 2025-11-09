using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace PropertyBagLibrary;

public delegate Task<(bool, string? oldValue)> ProcessColumnDelegate(IDapperContext dapperContext, 
    DataColumn dataColumn, DataRow row, string tableName, string primaryKeyColumn, string columnToFind,
    string columnToPut);