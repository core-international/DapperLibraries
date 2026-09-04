namespace DapperLibrary.DbContexts;

internal class InstanceOnConnectionStringPatching
{
    private readonly string connectionStringSettings;

    public InstanceOnConnectionStringPatching(string connectionStringSettings, IDapperContext dataBase)
    {
        this.connectionStringSettings = connectionStringSettings;
    }

    public void OnInstanceOnConnectionStringPatching(object _, ConnectionStringEventArgs e)
    {
        e.ConnectionString = connectionStringSettings;
    }

}