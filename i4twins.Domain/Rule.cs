namespace i4twins.Domain;

public class Rule
{
    public long Id { get; init; }
    public required string Name { get; init; }
    public string? DeviceId { get; init; }
    public required string Metric { get; init; }
    public required string Operator { get; init; }
    public decimal? ThresholdMin { get; init; }
    public decimal? ThresholdMax { get; init; }
    public int? DurationSeconds { get; init; }
    public bool Enabled { get; init; } = true;
}