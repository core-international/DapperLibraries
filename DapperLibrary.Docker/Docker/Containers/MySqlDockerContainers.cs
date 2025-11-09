using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.MySql.DbContexts;
using MySql.Data.MySqlClient;
using System;
using DapperLibrary.Docker.Containers.BaseClasses;
using DapperLibrary.Docker.Containers.Builders;
using Testcontainers.MySql;

namespace DapperLibrary.Docker.Containers;

public class MySqlDockerContainers : SqlDockerContainers<DockerMySqlBuilder>
{
    private MySqlDockerContainers()
    {

    }

    public static MySqlDockerContainers Instance { get; } = new MySqlDockerContainers();

    public override string DockerImage { get; set; } = "mysql:8.0";

    protected override Func<string, IDapperContext> CreateDapperContext { get; } =
        new Func<string, IDapperContext>((connectionString) => new MySqlDapperContext(
            new DapperConnectionStringSettings(
                "Testcontainers.MySql",
                connectionString,
                typeof(MySqlCommand).Namespace!)));

    protected override Func<ISqlBuilder> CreateBuilder { get; } = 
        new Func<ISqlBuilder>(() => new DockerMySqlBuilder(new MySqlBuilder()));
}