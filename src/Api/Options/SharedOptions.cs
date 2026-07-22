namespace Api.Options;

sealed record SharedOptions
{
    public int MaxRetries { get; init; }
    public string WelcomeMessage { get; init; } = string.Empty;
    public DateTimeOffset ReleaseAt { get; init; }
}