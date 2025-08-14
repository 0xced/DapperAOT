using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace Dapper.AOT.Test.Integration;

[CollectionDefinition(Collection)]
public class SharedSqlClient : ICollectionFixture<SqlClientFixture>
{
    public const string Collection = nameof(SharedSqlClient);
}

public sealed class SqlClientFixture(IMessageSink messageSink) : MsSqlFixture(messageSink)
{
#if NETFRAMEWORK
    const string FrameworkSuffix = "_NETFX";
#else
    const string FrameworkSuffix = "_NETCA";
#endif
    public const string AotIntegrationDynamicTests = nameof(AotIntegrationDynamicTests) + FrameworkSuffix;
    public const string AotIntegrationBatchTests = nameof(AotIntegrationBatchTests) + FrameworkSuffix;

    protected override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        BlindTry($"drop table {AotIntegrationBatchTests};");
        BlindTry($"drop table {AotIntegrationDynamicTests};");
        BlindTry($"create table {AotIntegrationBatchTests}(Id int not null identity(1,1), Name nvarchar(200) not null);");
        BlindTry($"create table {AotIntegrationDynamicTests}(Id int not null identity(1,1), Name nvarchar(200) not null);");

        await MsSqlConnection.ExecuteAsync($"""
                                            truncate table {AotIntegrationDynamicTests};
                                            insert {AotIntegrationDynamicTests} (Name) values ('Fred'), ('Barney'), ('Wilma'), ('Betty');
                                            """);
        return;

        void BlindTry(string sql)
        {
            try
            {
                MsSqlConnection.Execute(sql);
            }
            catch
            {
                // swallow
            }
        }
    }
}
