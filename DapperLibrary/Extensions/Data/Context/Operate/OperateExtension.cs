using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using DapperLibrary.DbContexts;

namespace DapperLibrary.Extensions.Data.Context.Operate
{
    public static class OperateExtension
    {
        /// <summary>
        /// Gets the table columns from database.
        /// </summary>
        /// <param name="dapperContext">The dapper context.</param>
        /// <param name="dataTable">The data table.</param>
        /// <returns>DataColumnCollection.</returns>
        public static DataColumnCollection GetTableColumnsFromDb(this DapperContext dapperContext,
            DataTable dataTable)
        {
            return dapperContext.GetTableColumnsFromDbWithConnection(dapperContext.ConnectionStringToRead, dataTable);
        }
    }
}
