namespace i4twins.Domain;

public sealed record ProcessingJob
{
    public Guid Id { get; set; }
    public string FilePath { get; set; }
    public DateTimeOffset Ts { get; set; } = DateTimeOffset.UtcNow;
    public int TotalLines { get; set; }
    public int Parsed { get; set; }
    public int Stored { get; set; }
    public int Duplicates { get; set; }
    public int Invalid { get; set; }
};
