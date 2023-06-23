using System.Data;
using System.Data.Common;

namespace DapperLibrary.Internals.Model;

internal delegate bool ProcessDataRowBeforeSave(
    DataRow sourceDataReader, DbParameter[] fieldValues, string tableName,
    DmlCommandType commandType, int rowIndex, string[] primaryKeys);