using System.Data;
using DapperLibrary.Data.Wrappers.Base;

namespace DapperLibrary.Merge.Tests.TestHelpers;

internal class TestWrapper : WrapperBase
{
    public override DataTable? DataTable { get; protected internal set; }
    public override string? TableName { get; protected internal set; }
}