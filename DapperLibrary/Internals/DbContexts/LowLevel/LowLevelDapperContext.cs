namespace DapperLibrary.DbContexts.LowLevel;

internal partial class LowLevelDapperContext : ILowLevelDapperContext
{
    private readonly DapperContext parent;

    public LowLevelDapperContext(DapperContext parent)
    {
        this.parent = parent;
    }

}