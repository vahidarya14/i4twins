using i4twins.Domain;
using i4twins.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace i4twins.Application;

public readonly record struct SensorKey(string DeviceId, string Metric, DateTimeOffset Ts, int Seq);

public class EfImporter2(Appdbcontext dbContext, JsonlReader JsonlReader)
{
    public async Task ProcessAsync(ProcessingJob job, CancellationToken ct)
    {

        var validItems = await JsonlReader.ProcessAsync(job, ct);

        var uniqueItems = new List<SensorData>();
        var keys = new HashSet<SensorKey>();
        long duplicateCount = 0;
        foreach (var item in validItems)
        {
            var key = new SensorKey(item.DeviceId, item.Metric, item.Ts, item.Seq);
            if (!keys.Add(key))
            {
                duplicateCount++;
                continue;
            }
            uniqueItems.Add(item);
        }


        //----------
        var existingKeys = new HashSet<SensorKey>();
        var deviceIds = uniqueItems.Select(x => x.DeviceId).Distinct().ToArray();
        foreach (var batch in deviceIds.Chunk(500))
        {
            var existing = dbContext.SensorDatas
                .AsNoTracking()
                .Where(x => batch.Contains(x.DeviceId))
                .Select(x => new
                {
                    x.DeviceId,
                    x.Metric,
                    x.Ts,
                    x.Seq
                })
                .ToList();

            foreach (var item in existing)
            {
                existingKeys.Add(new SensorKey(item.DeviceId, item.Metric, item.Ts, item.Seq));
            }
        }


        ///////
        var newItems = uniqueItems
                        .Where(x => !existingKeys.Contains(new SensorKey(x.DeviceId, x.Metric, x.Ts, x.Seq)))
                        .ToList();

        dbContext.SensorDatas.AddRange(newItems);
        await dbContext.SaveChangesAsync();

    }
}