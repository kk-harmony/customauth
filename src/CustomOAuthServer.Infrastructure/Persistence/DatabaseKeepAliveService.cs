using CustomOAuthServer.Application.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace CustomOAuthServer.Infrastructure.Persistence;

public sealed class DatabaseKeepAliveService(
    NpgsqlDataSource dataSource,
    IOptions<DatabaseKeepAliveOptions> keepAliveOptions,
    ILogger<DatabaseKeepAliveService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = keepAliveOptions.Value;
        if (!options.Enabled)
        {
            return;
        }

        var interval = options.Interval > TimeSpan.Zero
            ? options.Interval
            : TimeSpan.FromDays(1);

        logger.LogInformation("Database keep-alive enabled with interval {Interval}", interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            await PingAsync(stoppingToken);

            try
            {
                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task PingAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1";
            await command.ExecuteScalarAsync(cancellationToken);
            logger.LogInformation("Database keep-alive ping succeeded");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database keep-alive ping failed");
        }
    }
}
