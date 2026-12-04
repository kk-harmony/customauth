namespace CustomOAuthServer.Application.Options;

public sealed class DatabaseKeepAliveOptions
{
    public const string SectionName = "DatabaseKeepAlive";

    /// <summary>When true, a background worker periodically runs SELECT 1.</summary>
    public bool Enabled { get; set; }

    /// <summary>Delay between pings. Defaults to one day.</summary>
    public TimeSpan Interval { get; set; } = TimeSpan.FromDays(1);
}
