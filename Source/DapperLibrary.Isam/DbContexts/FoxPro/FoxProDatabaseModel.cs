using DapperLibrary.Model;

namespace DapperLibrary.Isam.DbContexts.FoxPro;

/// <summary>The shared ISAM dialect with the FoxPro type map.</summary>
public class FoxProDatabaseModel : IsamDatabaseModel
{
    public override IDatabaseModelTypes Types { get; } = new FoxProDatabaseModelTypes();

    protected override IsamDatabaseModel CreateInstance()
    {
        return new FoxProDatabaseModel();
    }
}
