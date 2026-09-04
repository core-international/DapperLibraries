using System;
using System.Data;

namespace DapperLibrary.Model;

public interface IParameterModel
{
    string ParameterPrefix { get; set; }
    bool AddIndex { get; set; }
    Func<IDatabaseModel,IDbCommand,string,object?[]?,string> PrepareCommandParameters { get; set; }
    string ParameterName { get; set; }
}