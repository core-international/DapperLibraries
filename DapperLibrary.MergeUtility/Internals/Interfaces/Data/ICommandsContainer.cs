namespace DapperLibrary.Internals.Interfaces.Data;

internal interface ICommandsContainer
{
    string DeleteSql { get; set; }

    string SelectSql { get; set; }

    string UpdateSql { get; set; }

    string InsertSql { get; set; }
}