#if NET461
extern alias ms;
using DataRow = ms::System.Data.DataRow;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using DataRow = System.Data.DataRow;
using DbParameter = System.Data.Common.DbParameter;
#endif

namespace DapperLibrary.Model;

internal delegate bool ProcessDataRowBeforeSave(
    DataRow sourceDataReader, DbParameter[]? fieldValues, string? tableName,
    DmlCommandType commandType, int rowIndex, string[]? primaryKeys);