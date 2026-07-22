namespace Api.Options;

sealed record ProcessingOptions
{
    public DateOnly EffectiveDate { get; init; }
    public TimeSpan Timeout { get; init; }
    public long MaximumItems { get; init; }
    public string[] Regions { get; init; } = [];
}