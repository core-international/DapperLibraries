using System.ComponentModel;

namespace DapperLibrary.DbContexts;

internal interface IDapperContextInternal
{
    void OnBeforeSaveTable(CancelEventArgs e);
    CommandBehaviorHandler? CommandBehaviorHelper { get; set; }
}