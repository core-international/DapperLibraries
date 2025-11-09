using DapperLibrary.DbContexts;

namespace DapperLibrary.Use;

public interface IUseDockerDapperContext
{
    IDapperContext? GetDapperContext(bool useDocker);
}