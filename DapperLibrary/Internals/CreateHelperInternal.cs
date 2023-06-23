using System.Collections.Generic;
using System.Data;
using DapperLibrary.DbContexts;
using DapperLibrary.Extensions.Data.Manipulation;
using DapperLibrary.Model;

namespace DapperLibrary.Internals;

internal class CreateHelperInternal
{
    private readonly DapperContext _dapperContext;

    public CreateHelperInternal(DapperContext dapperContext)
    {
        _dapperContext = dapperContext;
    }

    public string CreateDelete(DatabaseModel databaseModel, string tableName, string[] fieldNames, string where,
        out NameFieldNameVersion[] parameters)
    {
        string commandText;
        int i;
        var strDelete = "delete from ";
        strDelete = strDelete + databaseModel.EncloseInIdentifiers(tableName) + " ";
        var parametersList = new List<NameFieldNameVersion>();
        for (i = 0; i < fieldNames.Length; i++)
        {
            if (i == 0)
            {
                strDelete += " WHERE ";
            }
            string fieldName = fieldNames[i];
            parametersList.Add(
                new NameFieldNameVersion($"{_dapperContext.ParameterModel.ParameterPrefix}{"Original_" + fieldNames[i]}", fieldName, DataRowVersion.Original));
            strDelete += $"{databaseModel.EncloseInIdentifiers(fieldName)}={parametersList[parametersList.Count - 1].Name}";
            if (i != fieldNames.Length - 1)
            {
                strDelete += " AND ";
            }
        }


        commandText = strDelete + (string.IsNullOrEmpty(where) ? string.Empty : $" AND {where}");
        parameters = parametersList.ToArray();
        return commandText;
    }

    public string CreateInsert(DatabaseModel databaseModel, string tableName, string[] fieldNames,
        bool[] isAutoIncrement,
        out NameFieldNameVersion[] parameters)
    {
        int i;
        var n = 0;
        var strInsert = "insert into ";
        strInsert = strInsert + databaseModel.EncloseInIdentifiers(tableName) + " (";
        for (i = 0; i < fieldNames.Length; i++)
        {
            if (isAutoIncrement[i])
            {
                n++;
                continue;
            }

            if (i - n != 0)
            {
                strInsert += ", ";
            }

            strInsert += databaseModel.EncloseInIdentifiers(fieldNames[i]);
        }

        var strValues = ") values (";
        n = 0;
        for (i = 0; i < fieldNames.Length; i++)
        {
            if (isAutoIncrement[i])
            {
                n++;
                continue;
            }

            if (i - n != 0)
            {
                strValues += ", ";
            }

            strValues += $"{_dapperContext.ParameterModel.ParameterPrefix}{fieldNames[i]}";
        }

        strValues += ")";
        var parametersList = new List<NameFieldNameVersion>();
        for (i = 0; i < fieldNames.Length; i++)
        {
            string item3 = fieldNames[i];
            parametersList.Add(
                new NameFieldNameVersion($"{_dapperContext.ParameterModel.ParameterPrefix}{fieldNames[i]}", item3, DataRowVersion.Current));
        }

        var commandText = strInsert + strValues;
        parameters = parametersList.ToArray();
        return commandText;
    }

    public string CreateUpdate(DatabaseModel databaseModel, string tableName, string[] fieldNames,
        bool[] isAutoIncrement, string where,
        out NameFieldNameVersion[] parameters)
    {
        string commandText;
        int i;
        var strUpdate = "update " + tableName + " set ";
        var parametersList = new List<NameFieldNameVersion>();
        var n = 0;
        for (i = 0; i < fieldNames.Length; i++)
        {
            if (!isAutoIncrement[i])
            {
                if (i - n != 0)
                {
                    strUpdate += ", ";
                }

                strUpdate += databaseModel.EncloseInIdentifiers(fieldNames[i]) + " = " +
                             $"{_dapperContext.ParameterModel.ParameterPrefix}{fieldNames[i]}";
            }
            else
            {
                n++;
            }

            string fieldName = fieldNames[i];
            parametersList.Add(
                new NameFieldNameVersion($"{_dapperContext.ParameterModel.ParameterPrefix}{fieldNames[i]}", fieldName, DataRowVersion.Current));
        }

        for (i = 0; i < fieldNames.Length; i++)
        {
            if (i == 0)
            {
                strUpdate += " WHERE ";
            }
            string fieldName = fieldNames[i];
            parametersList.Add(
                new NameFieldNameVersion($"{_dapperContext.ParameterModel.ParameterPrefix}{"Original_" + fieldNames[i]}", fieldName, DataRowVersion.Original));
            strUpdate += $"{fieldName}={parametersList[parametersList.Count - 1].Name}";
            if (i != fieldNames.Length-1)
            {
                strUpdate += " AND ";
            }
        }

        commandText = strUpdate + (string.IsNullOrEmpty(where)?string.Empty:$" AND {where}");
        parameters = parametersList.ToArray();
        return commandText;
    }
}