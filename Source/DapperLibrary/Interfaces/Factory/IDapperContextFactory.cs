using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Model;
using System;
using System.Collections.Generic;

namespace DapperLibrary.Factory;

public interface IDapperContextFactory
{
    event EventHandler<ConnectionStringEventArgs>? ConnectionStringPatching;

    Func<IDatabaseModel, IDatabaseModel>? PostCreateDatabaseModel { get; set; }

    string DefaultConnectionStringToRead { get; set; }

    /// <summary>
    /// The live contexts known to the factory. Entries are held weakly, so a context that the
    /// caller failed to dispose can still be garbage collected and disappears from this list when
    /// it is.
    /// </summary>
    IList<IDapperContext> DapperContexts { get; }

    IDapperContext? CreateDapperContext(CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses);

    IDapperContext? CreateDapperContext(IContextCreator? contextCreator, CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses);

    IDapperContext? CreateDapperContext(DapperConnectionStringSettings? connectionStringSettings, CloseConnection closeConnection = CloseConnection.WhenDataReaderCloses);

    IDapperContext? CreateDapperContext(IContextCreator? contextCreator,
        DapperConnectionStringSettings? connectionStringSettings, CloseConnection closeConnection);
}