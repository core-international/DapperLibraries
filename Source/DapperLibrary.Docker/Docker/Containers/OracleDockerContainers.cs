using DapperLibrary.Configuration;
using DapperLibrary.DbContexts;
using DapperLibrary.Oracle.DbContexts;
using System;
using DapperLibrary.Docker.Containers.BaseClasses;
using DapperLibrary.Docker.Containers.Builders;
using Oracle.ManagedDataAccess.Client;
using Testcontainers.Oracle;

namespace DapperLibrary.Docker.Containers;

public class OracleDockerContainers : SqlDockerContainers<DockerOracleBuilder>
{
    private OracleDockerContainers()
    {

    }

    public static OracleDockerContainers Instance { get; } = new OracleDockerContainers();

    public override string DockerImage { get; set; } = "gvenzl/oracle-xe:21.3.0-slim-faststart";

    protected override Func<string, IDapperContext> CreateDapperContext { get; } =
        new Func<string, IDapperContext>((connectionString) => new OracleDapperContext(
            new DapperConnectionStringSettings(
                "Testcontainers.Oracle",
                connectionString,
                typeof(OracleCommand).Namespace!)));

    protected override Func<ISqlBuilder> CreateBuilder { get; } = 
        new Func<ISqlBuilder>(() => new DockerOracleBuilder(new OracleBuilder()));
}