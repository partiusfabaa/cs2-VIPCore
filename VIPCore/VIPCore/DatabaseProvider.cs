using System.Data.Common;
using MySqlConnector;
using VIPCore.Configs;

namespace VIPCore;

public class DatabaseProvider(Config<VipConfig> coreConfig)
{
    public string ConnectionString { get; } = BuildConnectionString(coreConfig.Value.Connection);

    private static string BuildConnectionString(VipConnection data)
    {
        if (data.MaximumPoolSize == 0 || data.MinimumPoolSize > data.MaximumPoolSize)
            throw new ArgumentException(
                "In vip_core.json, Connection.MaximumPoolSize must be positive and at least Connection.MinimumPoolSize.");

        return new MySqlConnectionStringBuilder
        {
            Server = data.Host,
            Database = data.Database,
            UserID = data.User,
            Password = data.Password,
            Port = data.Port,
            Pooling = true,
            MinimumPoolSize = data.MinimumPoolSize,
            MaximumPoolSize = data.MaximumPoolSize,
            ConnectionIdleTimeout = 30
        }.ConnectionString;
    }

    public async Task<DbConnection> OpenConnectionAsync()
    {
        var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
}
