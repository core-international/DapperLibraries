using System;
using DapperLibrary.Model;

namespace DapperLibrary.Isam.DbContexts.FoxPro;

/// <summary>
/// The ISAM provider factory with the FoxPro dialect. The client factory, the data adapter and the row events
/// are the ISAM ones: a FoxPro table is opened by the same ADO.NET provider.
/// </summary>
public class FoxProProviderFactory : IsamProviderFactory
{
    public override Func<IDatabaseModel> CreateDatabaseModel { get; set; } = () => new FoxProDatabaseModel();
}
