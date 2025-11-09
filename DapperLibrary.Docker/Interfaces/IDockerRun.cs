using System.Threading.Tasks;

namespace DapperLibrary.Docker;

public interface IDockerRun
{
    bool IsRunning();
    Task<bool> IsRunningAsync();
}