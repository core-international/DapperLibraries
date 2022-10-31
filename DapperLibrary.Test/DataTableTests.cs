// ***********************************************************************
// Assembly         : DataAccess.Test
// Author           : Piero Viano
// Created          : 12-28-2021
//
// Last Modified By : Piero Viano
// Last Modified On : 12-31-2021
// ***********************************************************************
// <copyright file="DataTableTests.cs" company="DataAccess.Test">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Data;
using DapperLibrary.Extensions.Data.Context;
using DapperLibrary.Extensions.Data.Conversion;
using DapperLibrary.MockSqlServer.DbContexts;
using Xunit;

namespace DapperLibrary.Test
{
    /// <summary>
    ///     Defines test class DataTableTests.
    /// </summary>
    public class DataTableTests
    {
        /// <summary>
        ///     Defines the test method DataAdapterTests.
        /// </summary>
        [Fact]
        public async Task DataAdapterTests()
        {
            var dataTable = new DataTable("Temp");
            dataTable.Columns.Add("A");
            dataTable.Columns.Add("B");
            dataTable.Columns.Add("C");
            var dataRow = dataTable.NewRow();
            dataRow["A"] = "A";
            dataRow["b"] = "B";
            dataRow["c"] = "C";
            dataTable.Rows.Add(dataRow);
            int saveDataTable;
            string? scalar;
            using (var dataBase = MockedSqlDapperContext.GetInstance())
            {
                await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
                int primaryKeySize = 100;
                await dataBase.CreateDataTableIfNotExistsAsync(dataTable, primaryKeySize,null).ConfigureAwait(false);
                await dataBase.SaveDataTableAsync(dataTable).ConfigureAwait(false);
                var tableName = dataTable.TableName;
                dataTable = await dataBase.GetDataTableAsync($"SELECT * FROM {tableName}").ConfigureAwait(false);
                dataTable.Rows[0]["A"] = "1";
                dataTable.TableName=tableName;
                saveDataTable = await dataBase.SaveDataTableAsync(dataTable).ConfigureAwait(false);
                scalar = await dataBase.GetScalarAsync<string>("select A from temp where a={0}", 1).ConfigureAwait(false);

                await dataBase.DropTableIfExistsAsync(dataTable).ConfigureAwait(false);
            }
            Assert.Equal(1, saveDataTable);
            Assert.Equal("1", scalar);
        }
    }
}