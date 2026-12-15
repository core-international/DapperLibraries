#pragma warning disable CS8620

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using Dapper;
using DapperLibrary.DbContexts;
using DapperLibrary.Model;

namespace DapperLibrary;

internal static class DynamicParametersExtensions
{
    public static void SetOutputParameterValues(this IDapperContext context, 
        List<object> values, DbCommand command)
    {
        var databaseModel = context.DatabaseModel;
        SetOutputParameterValues(databaseModel, values, command);
    }

    public static void SetOutputParameterValues(this IDatabaseModel databaseModel, 
        List<object> values, DbCommand command)
    {
        var dbParameters = command.Parameters.Cast<DbParameter>();
        var outputParameterNames = dbParameters
            .Where(p => p.Direction == ParameterDirection.Output || 
                        p.Direction == ParameterDirection.InputOutput ||
                        p.Direction == ParameterDirection.ReturnValue).Select(p => 
                p.ParameterName).ToArray();
        if (outputParameterNames.Length == 0)
        {
            // Nothing to copy back. The index map below is built by parsing every parameter's name,
            // which only succeeds for names the parameter model generated with its own prefix; a
            // command whose parameters were named some other way would throw here while having no
            // output value to copy in the first place.
            return;
        }

        var dictionary = dbParameters.Select(p => p.ParameterName).ToDictionary(n =>
            n.TrimStart(databaseModel.ParameterPrefix)
            .Substring(databaseModel.ParameterName.Length)
            .ToInt32());
        foreach (var index in dictionary.Keys)
        {
            var name = dictionary[index];
            if (outputParameterNames.Contains(name))
            {
                var value = command.Parameters[name].Value;
                values[index] = value;
            }
        }
    }

    public static void SetOutputParameterValues(this IDapperContext context, object[] values, 
        DbCommand command)
    {
        if (context is DapperContext { ParameterModel.IsPositional: true } dapperContext)
        {
            // Positional parameters follow the text, not the values, so their names carry the index.
            foreach (var parameter in command.Parameters.Cast<DbParameter>())
            {
                var index = dapperContext.ParameterModel.PositionalIndex(parameter.ParameterName);
                if (parameter.Direction != ParameterDirection.Input && index >= 0 && index < values.Length)
                {
                    values[index] = parameter.Value;
                }
            }

            return;
        }

        var databaseModel = context.DatabaseModel;
        SetOutputParameterValues(databaseModel, values, command);
    }

    public static void SetOutputParameterValues(this IDatabaseModel databaseModel, object[] values, 
        DbCommand command)
    {
        var dbParameters = command.Parameters.Cast<DbParameter>();
        var outputParameterNames = dbParameters
            .Where(p => p.Direction == ParameterDirection.Output || 
                        p.Direction == ParameterDirection.InputOutput ||
                        p.Direction == ParameterDirection.ReturnValue).Select(p => 
                p.ParameterName.TrimStart(databaseModel.ParameterPrefix)).ToArray();
        var strings = dbParameters.Select(p => p.ParameterName).ToArray();
        var dictionary = new Dictionary<int, string>();
        for (var index = 0; index < strings.Length; index++)
        {
            var s = strings[index];
            dictionary.Add(index, s.TrimStart(databaseModel.ParameterPrefix));
        }

        foreach (var index in dictionary.Keys)
        {
            var name = dictionary[index];
            if (outputParameterNames.Contains(name))
            {
                var parameterName = name;
                var key = databaseModel.ParameterPrefix + parameterName;
                object value;
                if (command.Parameters.Contains(key))
                {
                    value = command.Parameters[key].Value;
                }
                else
                {
                    value = command.Parameters[parameterName].Value;
                }
                values[index] = value;
            }
        }
    }

    public static void SetOutputParameterValues(this IDapperContext context, object[] values,
        DynamicParameters parameters, string[] outputParameterNames, string[] parametersNames)
    {
        var dictionary = new Dictionary<int, string>();
        for (var index = 0; index < parametersNames.Length; index++)
        {
            var parameter = parametersNames[index];
            dictionary.Add(index, parameter.TrimStart(context.DatabaseModel.ParameterPrefix));
        }

        outputParameterNames = outputParameterNames.Select(o => 
            o.TrimStart(context.DatabaseModel.ParameterPrefix)).ToArray();
        foreach (var index in dictionary.Keys)
        {
            var name = dictionary[index];
            if (outputParameterNames.Contains(name))
            {
                var value = parameters.Get<object>(name);
                values[index] = value;
            }
        }
    }
}