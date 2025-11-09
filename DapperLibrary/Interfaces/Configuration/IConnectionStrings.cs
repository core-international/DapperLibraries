namespace DapperLibrary.Configuration;

public interface IConnectionStrings
{
    DapperConnectionStringSettings this[string connectionStringName] { get; }
    DapperConnectionStringSettings Current { get; }
}