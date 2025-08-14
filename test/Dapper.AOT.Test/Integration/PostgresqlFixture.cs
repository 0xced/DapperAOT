using System;
using System.Data.Common;
using System.Threading.Tasks;
using Npgsql;
using Testcontainers.PostgreSql;
using Testcontainers.Xunit;
using Xunit;
using Xunit.Abstractions;

namespace Dapper.AOT.Test.Integration;

[CollectionDefinition(Collection)]
public class SharedPostgresqlClient : ICollectionFixture<PostgresqlFixture>
{
    public const string Collection = nameof(SharedPostgresqlClient);
}

public sealed class PostgresqlFixture(IMessageSink messageSink) : DbContainerFixture<PostgreSqlBuilder, PostgreSqlContainer>(messageSink)
{
    private DbConnection? _connection;

    public DbConnection NpgsqlConnection => _connection ?? throw new InvalidOperationException($"The connection is only available after {nameof(InitializeAsync)} has executed.");

    public override DbProviderFactory DbProviderFactory => NpgsqlFactory.Instance;

    protected override PostgreSqlBuilder Configure(PostgreSqlBuilder builder) => builder
        .WithName("Dapper.AOT.Test.SharedPostgresqlClient")
        .WithImage("postgres:15-alpine");

    protected override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        _connection = CreateConnection();
        await _connection.OpenAsync();
    }
}
