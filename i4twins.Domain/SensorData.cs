namespace i4twins.Domain;
public record SensorData
{
    public long Id { get; set; }
    public Guid JobId { get; set; }
    public string DeviceId { get; set; }
    public string Metric { get; set; }
    public DateTimeOffset Ts { get; set; }
    public decimal Value { get; set; }
    public int Seq { get; set; }


   public static IReadOnlyCollection<string> ValidMetrics => ["temperature", "pressure", "vibration"];
}
