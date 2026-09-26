using DapperLibrary.DbContexts;
using Microsoft.Extensions.Configuration;
using System;
using DapperLibrary.Configuration;
using DapperLibrary.Creation;
using DapperLibrary.DbContexts.Creation;
using DapperLibrary.Factory;
using Isam.Data.IsamClient;
using Isam.Data.IsamClient.Excel;

namespace DapperLibrary.Excel.DbContexts;

/// <summary>
/// A <see cref="DapperContext" /> over an Excel workbook, through the same ISAM provider: the connection
/// string's Data Source is an .xls/.xlsx file (or a directory of them) and its tables are the worksheets,
/// ranges and named ranges.
/// </summary>
public class ExcelDapperContext : DapperContext
{
    private static readonly IDapperConfigurationManager dapperConfigurationManager = new DapperConfigurationManager(typeof(IsamClientFactory).Namespace);

    static ExcelDapperContext()
    {
        // The provider loads the Excel format by name the first time a connection asks for one, so this is
        // only the explicit form of what referencing the package already does - and it survives trimming.
        ExcelFormatRegistration.Register();
    }

    public ExcelDapperContext()
        : this(dapperConfigurationManager.ConnectionStrings[DapperContextFactory.Instance.DefaultConnectionStringToRead])
    {
    }

    public ExcelDapperContext(DapperConnectionStringSettings? alias)
        : base(new ExcelProviderFactory(), alias, dapperConfigurationManager)
    {
    }

    public ExcelDapperContext(IConfiguration? configuration = null)
        : base(new ExcelProviderFactory(), configuration, dapperConfigurationManager)
    {
    }

    public static IContextCreator Use()
    {
        return Use(((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator());
    }

    public static IContextCreator Use(IContextCreator contextCreator)
    {
        DapperContextDefaults.GetInstance(contextCreator.GetLogger).ProviderName = typeof(IsamClientFactory).Namespace;
        contextCreator.CreateContext = connection =>
        {
            var dapperContext = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureConnection(connection, typeof(IsamClientFactory).Namespace!) == null
                ? null
                : new ExcelDapperContext(connection);

            contextCreator.RaiseContextCreated(dapperContext);
            if (DapperContextFactory.Instance.PostCreateDatabaseModel != null && dapperContext != null)
            {
                ((DapperContext)dapperContext).DatabaseModel = DapperContextFactory.Instance.PostCreateDatabaseModel.Invoke(dapperContext.DatabaseModel);
            }

            return dapperContext;
        };

        return contextCreator;
    }

    public static IContextCreator Use(string connectionString, string providerName)
    {
        var contextCreator = ((DapperContextFactoryInternal)DapperContextFactory.Instance).EnsureContextCreator(
            connectionString,
            providerName,
            settings => new ExcelDapperContext(settings)
        );
        return Use(contextCreator);
    }

    public static IContextCreator UseOnce()
    {
        var contextCreator = Use();
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    public static IContextCreator UseOnce(IContextCreator contextCreator)
    {
        contextCreator = Use(contextCreator);
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return contextCreator;
    }

    public static IContextCreator UseOnce(string connectionString, string providerName)
    {
        var contextCreator = Use(connectionString, providerName);
        contextCreator.ContextCreated += ContextCreator_ContextCreated;
        return Use(contextCreator);
    }

    private static void ContextCreator_ContextCreated(object sender, ValueEventArgs<IDapperContext> e)
    {
        if (e.Value != null)
        {
            e.Value.Disposed += new DisposedHandler((ContextCreator)sender).Value_Disposed;
        }
    }
}
