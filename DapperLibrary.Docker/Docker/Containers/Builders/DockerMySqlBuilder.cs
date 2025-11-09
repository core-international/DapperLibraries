using DotNet.Testcontainers.Containers;
using Testcontainers.MySql;

namespace DapperLibrary.Docker.Containers.Builders;

public class DockerMySqlBuilder : ISqlBuilder
{
    private readonly MySqlBuilder builder;

    public DockerMySqlBuilder(MySqlBuilder builder)
    {
        this.builder = builder;
    }

    public ISqlBuilder WithPassword(string password)
    {
        builder.WithPassword(password);
        return this;
    }

    public ISqlBuilder WithImage(string image)
    {
        builder.WithImage(image);
        return this;
    }

    public IDatabaseContainer Build()
    {
        return builder.Build();
    }
}