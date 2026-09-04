namespace DapperLibrary.Docker.Interfaces;

public interface IDockerInstaller
{
    bool EnsureIsInstalled();
    bool IsInstalled();
}