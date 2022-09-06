namespace DapperLibrary.Interfaces;

public interface IProgressNotifier
{
    void SetProgress(int value, int maxValue);
}