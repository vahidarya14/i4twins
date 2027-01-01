using i4twins.Domain;
using System.Text.Json;

namespace i4twins.Application;

public sealed class JsonlReader
{
    readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<IEnumerable<SensorData?>> ProcessAsync(ProcessingJob job, CancellationToken ct)
    {

        int totalLines = 0;
        int parsed = 0;
        int invalid = 0;

        string? line;
        List<string> metrics = ["temperature", "pressure", "vibration"];
        IList<SensorData?> items = [];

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
                items.Add(reading);
            }
            catch (JsonException)
            {
                invalid++;
                continue;
            }

        }
        return items;

    }


}
