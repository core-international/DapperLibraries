#if NET461
extern alias ms;
using DbDataReader = ms::System.Data.Common.DbDataReader;
#else
using DbDataReader = System.Data.Common.DbDataReader;
#endif
using System;

namespace DapperLibrary.Model;

internal class DataReaderItem
{
    private readonly DbDataReader _dataReader;

    public DataReaderItem(DbDataReader dataReader)
    {
        _dataReader = dataReader;
    }

    public object? this[string columnName]
    {
        get
        {
            object? obj = null;
            for (var i = 0; i < _dataReader.FieldCount; i++)
            {
                if (string.Compare(_dataReader.GetName(i), columnName,
                        StringComparison.InvariantCultureIgnoreCase) ==
                    0)
                {
                    obj = _dataReader[columnName];
                }
            }

            return obj;
        }
    }
}