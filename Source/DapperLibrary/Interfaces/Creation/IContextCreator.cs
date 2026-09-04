using System;
using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using Microsoft.Extensions.Logging;

namespace DapperLibrary.Creation;

public interface IContextCreator
{
    ILogger? GetLogger { get; }
    Func<DapperConnectionStringSettings, IDapperContext?>? CreateContext { get; set; }
    void Dispose();
    event EventHandler<ValueEventArgs<IDapperContext>>? ContextCreated;
    event EventHandler<CancelValueEventArgs<DapperConnectionStringSettings>>? CreatingConnection;

    ValueEventArgs<IDapperContext> RaiseContextCreated(
        IDapperContext? dapperContext);
}