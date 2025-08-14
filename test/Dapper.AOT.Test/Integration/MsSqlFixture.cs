using System;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Threading.Tasks;
using Testcontainers.MsSql;
using Testcontainers.Xunit;
using Xunit;
using Xunit.Abstractions;

namespace Dapper.AOT.Test.Integration;

[CollectionDefinition(Collection)]
public class SharedMsSqlClient : ICollectionFixture<MsSqlFixture>
{
    public const string Collection = nameof(SharedMsSqlClient);
}

public class MsSqlFixture(IMessageSink messageSink) : DbContainerFixture<MsSqlBuilder, MsSqlContainer>(messageSink)
{
    private DbConnection? _connection;

    public DbConnection MsSqlConnection => _connection ?? throw new InvalidOperationException($"The connection is only available after {nameof(InitializeAsync)} has executed.");

    public override DbProviderFactory DbProviderFactory => SqlClientFactory.Instance;

    protected override MsSqlBuilder Configure(MsSqlBuilder builder) => builder
        .WithName("Dapper.AOT.Test.SharedMsSqlClient")
        .WithImage("mcr.microsoft.com/mssql/server:2022-CU20-ubuntu-22.04");

    protected override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        _connection = CreateConnection();
        await _connection.OpenAsync();
    }

    protected override async Task DisposeAsyncCore()
    {
        await base.DisposeAsyncCore();

        if (_connection != null)
        {
#if NETFRAMEWORK
            _connection.Dispose();
#else
            await _connection.DisposeAsync();
#endif
        }
    }
}
