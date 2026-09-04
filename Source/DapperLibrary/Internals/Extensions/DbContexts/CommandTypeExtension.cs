using System;
using System.Data;
using System.Text.RegularExpressions;

namespace DapperLibrary.DbContexts;

internal static class CommandTypeExtension
{
    public static CommandType? CleanCommandType(this IDapperContext context, CommandType? commandType,
        ref string? commandText)
    {
        var providerFactory = ((DapperContext)context).Factory;
        var ns = providerFactory.ClientFactory.GetType().Namespace;
        if (ns?.Contains(".SqlClient") ?? false)
        {
            var replace = commandText;
            commandText = Regex.Replace(
                commandText ?? string.Empty,
                @"([\r\n\t ])(exec|execute)([\r\n\t ])",
                "", // keep surrounding characters
                RegexOptions.IgnoreCase);
            commandText = Regex.Replace(
                commandText,
                @"^(exec|execute)([\r\n\t ])",
                "",
                RegexOptions.IgnoreCase);
            if (commandText != replace)
            {
                commandType = CommandType.StoredProcedure;
                var indexOf = commandText.IndexOf(context.DatabaseModel.ParameterPrefix, 
                    StringComparison.InvariantCultureIgnoreCase);
                if (indexOf >= 0)
                {
                    commandText = commandText.Substring(0, indexOf).Trim();
                }
            }
        }
        else if (ns?.Contains("Oracle.") ?? false)
        {
            var replace = commandText;
            commandText = Regex.Replace(
                commandText ?? string.Empty,
                @"([\r\n\t ])execute([\r\n\t ])",
                "$1$2", // keep surrounding characters
                RegexOptions.IgnoreCase);
            commandText = Regex.Replace(
                commandText,
                @"^execute([\r\n\t ])",
                "",
                RegexOptions.IgnoreCase);
            if (commandText != replace)
            {
                commandType = CommandType.StoredProcedure;
                var indexOf = commandText.IndexOf(context.DatabaseModel.ParameterPrefix, 
                    StringComparison.InvariantCultureIgnoreCase);
                if (indexOf >= 0)
                {
                    commandText = commandText.Substring(0, indexOf).Trim();
                }
            }
        }
        else if ((ns?.Contains("Npgsql.") ?? false) || (ns?.Contains(".MySqlClient") ?? false))
        {
            var replace = commandText;
            commandText = Regex.Replace(
                commandText ?? string.Empty,
                @"([\r\n\t ])call([\r\n\t ])",
                "$1$2", // keep surrounding characters
                RegexOptions.IgnoreCase);
            commandText = Regex.Replace(
                commandText,
                @"^call([\r\n\t ])",
                "",
                RegexOptions.IgnoreCase);
            if (commandText != replace)
            {
                commandType = CommandType.StoredProcedure;
                var indexOf = commandText.IndexOf(context.DatabaseModel.ParameterPrefix, 
                    StringComparison.InvariantCultureIgnoreCase);
                if (indexOf >= 0)
                {
                    commandText = commandText.Substring(0, indexOf).Trim();
                }
            }
        }

        return commandType;
    }
}