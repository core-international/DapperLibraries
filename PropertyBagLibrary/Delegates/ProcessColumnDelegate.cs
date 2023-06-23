using System.Data;
using System.Threading.Tasks;
using DapperLibrary.DbContexts;

namespace PropertyBagLibrary.Delegates;

public delegate Task<(bool, string? oldValue)> ProcessColumnDelegate(DapperContext dapperContext, DataColumn dataColumn, DataRow row,
    string tableName, string primaryKeyColumn, string columnToFind, string columnToPut);