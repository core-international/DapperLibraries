using System.Threading.Tasks;

namespace DapperLibrary.Docker;

public interface IDockerImage
{
    bool Exists(string imageName);
    Task<bool> ExistsAsync(string imageName);
}