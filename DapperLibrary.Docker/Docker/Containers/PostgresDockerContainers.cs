using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Postgres.DbContexts;
using System;
using DapperLibrary.Docker.Containers.BaseClasses;
using DapperLibrary.Docker.Containers.Builders;
using Npgsql;
using Testcontainers.PostgreSql;

namespace DapperLibrary.Docker.Containers;

public class PostgresDockerContainers : SqlDockerContainers<DockerPostgresBuilder>
{
    private PostgresDockerContainers()
    {

    }

    public static PostgresDockerContainers Instance { get; } = new PostgresDockerContainers();

    public override string DockerImage { get; set; } = "postgres:15.1";

    protected override Func<string, IDapperContext> CreateDapperContext { get; } =
        new Func<string, IDapperContext>((connectionString) => new PostgresDapperContext(
            new DapperConnectionStringSettings(
                "Testcontainers.Postgres",
                connectionString,
                typeof(NpgsqlCommand).Namespace!)));

    protected override Func<ISqlBuilder> CreateBuilder { get; } = 
        new Func<ISqlBuilder>(() => new DockerPostgresBuilder(new PostgreSqlBuilder()));
}