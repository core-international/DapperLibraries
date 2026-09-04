using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Docker.Containers.BaseClasses;
using DapperLibrary.Docker.Containers.Builders;
using DapperLibrary.Firebird.DbContexts;
using FirebirdSql.Data.FirebirdClient;
using System;
using Testcontainers.FirebirdSql;

namespace DapperLibrary.Docker.Containers;

public class FirebirdDockerContainers : SqlDockerContainers<DockerFirebirdBuilder>
{
    private FirebirdDockerContainers()
    {
        
    }

    public static IDatabaseDockerContainer Instance { get; } = new FirebirdDockerContainers();

    public override string DockerImage { get; set; } = "firebirdsql/firebird";

    protected override Func<string, IDapperContext> CreateDapperContext { get; } =
        new Func<string, IDapperContext>((connectionString) => new FirebirdDapperContext(
            new DapperConnectionStringSettings(
                "Testcontainers.Firebird",
                connectionString,
                typeof(FbCommand).Namespace!)));

    protected override Func<ISqlBuilder> CreateBuilder { get; } =
        new Func<ISqlBuilder>(() => new DockerFirebirdBuilder(new FirebirdSqlBuilder()));
}