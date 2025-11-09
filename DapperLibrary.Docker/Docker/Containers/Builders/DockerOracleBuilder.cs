using DotNet.Testcontainers.Containers;
using Testcontainers.Oracle;

namespace DapperLibrary.Docker.Containers.Builders;

public class DockerOracleBuilder : ISqlBuilder
{
    private readonly OracleBuilder builder;

    public DockerOracleBuilder(OracleBuilder builder)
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