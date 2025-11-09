using DotNet.Testcontainers.Containers;
using Testcontainers.FirebirdSql;

namespace DapperLibrary.Docker.Containers.Builders;

public class DockerFirebirdBuilder : ISqlBuilder
{
    private readonly FirebirdSqlBuilder builder;

    public DockerFirebirdBuilder(FirebirdSqlBuilder builder)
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