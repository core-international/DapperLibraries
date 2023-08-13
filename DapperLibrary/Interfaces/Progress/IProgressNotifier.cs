namespace DapperLibrary.Progress;

public interface IProgressNotifier
{
    void SetProgress(int value, int maxValue);
}