using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using System;
using System.Collections.Generic;

namespace DapperLibrary.Factory;

public interface IDapperContextFactory
{
    event EventHandler<ConnectionStringEventArgs>? ConnectionStringPatching;

    string DefaultConnectionStringToRead { get; set; }

    List<IDapperContext> DapperContexts { get; }

    IDapperContext CreateDapperContext(CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses);

    IDapperContext CreateDapperContext(IContextCreator? contextCreator, CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses);

    IDapperContext CreateDapperContext(DapperConnectionStringSettings? connectionStringSettings, CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses);

    IDapperContext CreateDapperContext(IContextCreator? contextCreator,
        DapperConnectionStringSettings? connectionStringSettings, CloseConnection closeConnection);
}