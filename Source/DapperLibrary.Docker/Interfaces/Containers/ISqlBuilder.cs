using DotNet.Testcontainers.Containers;

namespace DapperLibrary.Docker.Containers;

public interface ISqlBuilder
{
    ISqlBuilder WithPassword(string password);

    ISqlBuilder WithImage(string image);

    IDatabaseContainer Build();
}