#if NET461
extern alias ms;

using DataRow = ms::System.Data.DataRow;
using DbParameter = ms::System.Data.Common.DbParameter;
#else
using System.Data;
using System.Data.Common;
#endif

namespace DapperLibrary.Model;

internal delegate bool ProcessDataRowBeforeSave(
    DataRow sourceDataReader, DbParameter[]? fieldValues, string? tableName,
    DmlCommandType commandType, int rowIndex, string[]? primaryKeys);