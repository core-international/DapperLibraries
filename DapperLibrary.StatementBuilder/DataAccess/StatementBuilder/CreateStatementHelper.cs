using System;
using DapperLibrary.DbContexts;
using DapperLibrary.Interfaces.DataAccess.StatementBuilder;
using DapperLibrary.Internals.DataAccess.StatementBuilder;
using DapperLibrary.Models;

namespace DapperLibrary.DataAccess.StatementBuilder
{
    public partial class CreateStatementHelper: ICreateStatementHelper
    {
        private readonly CreateStatementHelperInternal _createStatementHelperInternal;

        public CreateStatementHelper(DapperContext database)
        {
            context = database;
            _createStatementHelperInternal = new CreateStatementHelperInternal(context);
        }

        public string ArrangeInsertForCounters(string tableName, out string insertSql, bool onOff)
        {
            insertSql = _createStatementHelperInternal.ArrangeInsertForCountersInternal(tableName, onOff);
            return insertSql;
        }

        public string CreateDeleteStatement(string tableName, ref int offset)
        {
            return _createStatementHelperInternal.CreateDeleteStatementInternal(tableName, null, ref offset);
        }

        public string CreateDeleteStatement(string tableName, string[] columnsUsedInWhere, ref int offset)
        {
            var returnVal =
                _createStatementHelperInternal.CreateDeleteStatementInternal(tableName, columnsUsedInWhere, ref offset);
            return returnVal;
        }

        public string CreateInsertStatement(string tableName, ref int offset,
            ref WritableTuple<string, object>[] columnValues,
            WritableTuple<string, object>[] sourceDataRowColumnNames, int ignoreCounters, string where)
        {
            var insertSql = _createStatementHelperInternal.CreateInsertStatementInternal(tableName, ref offset,
                ref columnValues,
                sourceDataRowColumnNames, ignoreCounters, where);
            return insertSql;
        }

        public string CreateSelectStatement(string tableName,
            string[] columnsUsedInWhere, ref int initialOffset)
        {
            return CreateSelectStatement(tableName, null, columnsUsedInWhere, null, ref initialOffset);
        }

        public string CreateSelectStatement(string tableName,
            string[] columnsUsedInWhere, Operators[] operators, ref int initialOffset)
        {
            return CreateSelectStatement(tableName, null, columnsUsedInWhere, operators, ref initialOffset);
        }

        public string CreateSelectStatement(string tableName, string[] columnsInSelectList,
            string[] columnsUsedInWhere, Operators[] operators, ref int initialOffset)
        {
            var returnVal = _createStatementHelperInternal.CreateSelectStatementInternal(tableName,
                columnsInSelectList,
                columnsUsedInWhere, operators, ref initialOffset);
            return returnVal;
        }

        public string CreateUpdateStatement(string tableName, string[] primaryKeys,
            string[] sourceDataRowTableColumnNames, ref int offset)
        {
            var returnVal = _createStatementHelperInternal.CreateUpdateStatementInternal(tableName, primaryKeys,
                sourceDataRowTableColumnNames, ref offset);
            return returnVal;
        }
    }
}