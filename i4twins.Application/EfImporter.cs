using i4twins.Domain;
using i4twins.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace i4twins.Application;

public sealed class EfImporter(Appdbcontext db)
{
    readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };
    const int BatchSize = 1;

    public async Task<ProcessingJob> ProcessAsync(ProcessingJob job, CancellationToken ct)
    {


        List<SensorData> batch = [with(BatchSize)];

        int totalLines = 0;
        int parsed = 0;
        int invalid = 0;
        int stored = 0;
        int duplicates = 0;

        string? line;
        List<string> metrics = ["temperature", "pressure", "vibration"];
        db.ProcessingJobs.Add(job);

        await using var stream = File.OpenRead(job.FilePath);
        using var reader = new StreamReader(stream);
        while ((line = await reader.ReadLineAsync(ct)) != null)
        {
            totalLines++;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            SensorData? reading;

            try
            {
                reading = JsonSerializer.Deserialize<SensorData>(line, jsonOptions);


                if (reading is null ||
                    string.IsNullOrWhiteSpace(reading.DeviceId) ||
                    string.IsNullOrWhiteSpace(reading.Metric) ||
                    !metrics.Contains(reading.Metric) ||
                    reading.Ts == default)
                {
                    invalid++;
                    continue;
                }

                parsed++;
                reading.JobId = job.Id;
                batch.Add(reading);
            }
            catch (JsonException)
            {
                invalid++;
                continue;
            }

            if (batch.Count >= BatchSize)
            {
                var result = await SaveBatchAsync(batch, ct);

                stored += result.Stored;
                duplicates += result.Duplicates;

                batch.Clear();
            }
        }


        if (batch.Count > 0)
        {
            var result = await SaveBatchAsync(batch, ct);

            stored += result.Stored;
            duplicates += result.Duplicates;
        }

        job.TotalLines = totalLines;
        job.Parsed = parsed;
        job.Stored = stored;
        job.Duplicates = duplicates;
        job.Invalid = invalid;
        await db.SaveChangesAsync();
        return job;
    }

    private async Task<(int Stored, int Duplicates)> SaveBatchAsync(List<SensorData> batch, CancellationToken cancellationToken)
    {
        var stored = 0;
        var duplicates = 0;

        foreach (var reading in batch)
        {
            db.SensorDatas.Add(reading);

            try
            {
                await db.SaveChangesAsync(cancellationToken);
                stored++;
            }
            catch (DbUpdateException ex)
            {
                db.Entry(reading).State = EntityState.Detached;

                duplicates++;
            }
            catch (Exception e)
            {
                var aa = e.GetType();
            }
        }

        return (stored, duplicates);
    }

}
