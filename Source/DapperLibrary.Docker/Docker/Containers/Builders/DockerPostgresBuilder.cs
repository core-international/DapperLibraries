using DotNet.Testcontainers.Containers;
using Testcontainers.PostgreSql;

namespace DapperLibrary.Docker.Containers.Builders;

public class DockerPostgresBuilder : ISqlBuilder
{
    private readonly PostgreSqlBuilder builder;

    public DockerPostgresBuilder(PostgreSqlBuilder builder)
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