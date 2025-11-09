namespace DapperLibrary.DbContexts;

public enum CloseConnection
{
    WhenDataReaderCloses,
    AtDispose,
    AsSoonAsPossible
}