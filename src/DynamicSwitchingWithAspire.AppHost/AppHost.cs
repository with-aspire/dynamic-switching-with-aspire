#pragma warning disable ASPIREINTERACTION001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

using System.Linq.Expressions;

var builder = DistributedApplication.CreateBuilder(args);

var dataSourceTypeParameter = builder.AddParameter("dataSourceType")
    .WithCustomInput((p) => new()
    {
        InputType = InputType.Choice,
        Label = "Data Source Type",
        Description = "Select the type of data source to use.",
        Options = new[]
        {
            KeyValuePair.Create("SqlServer", "SQL Server"),
            KeyValuePair.Create("Postgres", "PostgreSQL")
        },
        Required = true
    });

var sqlserver = builder.AddSqlServer("sqlserver");
var postgres = builder.AddPostgres("postgres");

var container = builder.AddContainer("nginx", "nginx")
    .WithEnvironment(async (context) =>
    {
        var dataSourceType = await dataSourceTypeParameter.Resource.GetValueAsync(context.CancellationToken);

        context.EnvironmentVariables.Add("DATA_SOURCE_TYPE", dataSourceType!);

        switch (dataSourceType)
        {
            case "SqlServer":
                context.EnvironmentVariables.Add("ConnectionStrings__datasource", sqlserver);
                break;
            case "Postgres":
                context.EnvironmentVariables.Add("ConnectionStrings__datasource", postgres);
                break;
            default:
                throw new InvalidOperationException($"Unsupported data source type: {dataSourceType}");
        }
    });

builder.Build().Run();
