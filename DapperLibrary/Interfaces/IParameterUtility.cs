using System.Data.Common;

namespace DapperLibrary.Interfaces;

public interface IParameterUtility
{
    DbParameter GetParameter(string name, object value);

    string GetParameterName(string name);
}