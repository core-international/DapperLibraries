using System.Data;
using DapperLibrary.DbContexts;

namespace PropertyBagLibrary.Delegates
{
    /// <summary>
    ///     ProcessColumnDelegate delegate.
    /// </summary>
    /// <param name="dapperContext">The dapper context.</param>
    /// <param name="dataColumn">The data column.</param>
    /// <param name="row">The row.</param>
    /// <param name="tableName">Name of the table.</param>
    /// <param name="primaryKeyColumn">The primary key column.</param>
    /// <param name="columnToFind">The column to find.</param>
    /// <param name="columnToPut">The column to put.</param>
    /// <param name="oldValue">The old value.</param>
    /// <returns></returns>
    public delegate bool ProcessColumnDelegate(DapperContext dapperContext, DataColumn dataColumn, DataRow row,
        string tableName, string primaryKeyColumn, string columnToFind, string columnToPut, out string? oldValue);
}