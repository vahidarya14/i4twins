using i4twins.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace i4twins.Application;

public class AggregateService(Appdbcontext db)
{
    public async Task<List<AggregateResult>> Aggregate(string deviceId, string metric, DateTimeOffset from, DateTimeOffset to, int bucketSeconds, CancellationToken cancellationToken)
    {
        try
        {
            var query = await db.SensorDatas.Where(x => x.DeviceId == deviceId &&
                                                       x.Metric == metric &&
                                                       x.Ts >= from &&
                                                       x.Ts <= to)
                                            .OrderBy(x => x.Ts)
                                            .ToListAsync(cancellationToken);

            var bucketCount = (int)Math.Ceiling((to - from).TotalSeconds / bucketSeconds);

            var result = new List<AggregateResult>();
            for (int i = 0; i < bucketCount; i += bucketSeconds)
            {
                var From2 = from.AddSeconds(i);
                var To2 = From2.AddSeconds(bucketSeconds);
                var _ls = query.Where(x => x.Ts >= From2 && x.Ts <= To2).ToList();
                if (_ls.Count == 0) continue;
                result.Add(new AggregateResult
                {
                    DeviceId = deviceId,
                    Metric = metric,
                    BucketSeconds = i,
                    From = from.AddSeconds(i),
                    To = from.AddSeconds(i + bucketSeconds),
                    Min = _ls.Min(x => x.Value),
                    Max = _ls.Max(x => x.Value),
                    Count =  _ls.Count
                });
            }



            return result;
        }
        catch (ArgumentException ex)
        {
            throw;
        }
    }
}
public record AggregateResult
{
    public DateTimeOffset From { get; set; }
    public DateTimeOffset To { get; set; }
    public required string DeviceId { get; init; }

    public required string Metric { get; init; }
    public required int BucketSeconds { get; init; }
    public int Count { get; init; }
    public decimal Min { get; init; }
    public decimal Max { get; init; }
}
