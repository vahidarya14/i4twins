using i4twins.Domain;
using i4twins.Infrastructure.Persistance;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace i4twins.Application;

public record SensorImportResult(int Total, int Inserted, int InValid, int Duplicates);

public sealed class SqlHightPerformanceImporter(JsonlReader processor, Appdbcontext db, IConfiguration config)
{
    public async Task<ProcessingJob> ProcessAsync(ProcessingJob job, CancellationToken ct)
    {
        var items = await processor.ProcessAsync(job, ct);
        var res = Import(items);
        job.TotalLines = res.Total;
        job.Parsed = res.Inserted;
        job.Stored = res.Inserted;
        job.Duplicates = res.Duplicates;
        job.Invalid = res.InValid;
        db.ProcessingJobs.Add(job);
        await db.SaveChangesAsync();
        return job;
    }

    SensorImportResult Import(IEnumerable<SensorData?> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        string _connectionString = config.GetConnectionString("sql");


        List<string> metrics = ["temperature", "pressure", "vibration"];

        var input = items.ToList();

        var validItems = new List<(long Index, SensorData Data)>();

        int invalid = 0;
        for (int i = 0; i < input.Count; i++)
        {
            var reading = input[i];

            if (reading is null ||
                string.IsNullOrWhiteSpace(reading.DeviceId) ||
                string.IsNullOrWhiteSpace(reading.Metric) ||
                !metrics.Contains(reading.Metric) ||
                reading.Ts == default)
            {
                invalid++;
                continue;
            }

            validItems.Add((i, reading!));
        }

        if (validItems.Count == 0)
            return new SensorImportResult(input.Count, 0, invalid, -1);


        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            //--------------------------------------
            const string sql = """
        SELECT TOP (0)
            JobId,
            DeviceId,
            Metric,
            Ts,
            Value,
            Seq
        INTO #TempSensorData
        FROM dbo.SensorDatas;

        ALTER TABLE #TempSensorData
        ADD InputOrdinal BIGINT NOT NULL;
        """;
            using var command = new SqlCommand(sql, connection, transaction);
            command.ExecuteNonQuery();

            //--------------------------------------
            var table = new DataTable();
            table.Columns.Add("JobId", typeof(Guid));
            table.Columns.Add("DeviceId", typeof(string));
            table.Columns.Add("Metric", typeof(string));
            table.Columns.Add("Ts", typeof(DateTimeOffset));
            table.Columns.Add("Value", typeof(decimal));
            table.Columns.Add("Seq", typeof(int));
            table.Columns.Add("InputOrdinal", typeof(int));
            foreach (var item in validItems)
                table.Rows.Add(item.Data.JobId,
                                item.Data.DeviceId,
                                item.Data.Metric,
                                item.Data.Ts,
                                item.Data.Value,
                                item.Data.Seq,
                                item.Index);
            using var bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, transaction);
            bulkCopy.DestinationTableName = "#TempSensorData";
            bulkCopy.BatchSize = 10000;
            bulkCopy.BulkCopyTimeout = 300;
            bulkCopy.WriteToServer(table);

            //--------------------------------------
            const string sql3 = """
        ;WITH Deduplicated AS
        (
            SELECT
                JobId,
                DeviceId,
                Metric,
                Ts,
                Value,
                Seq,
                ROW_NUMBER() OVER
                (
                    PARTITION BY
                        DeviceId,
                        Metric,
                        Ts,
                        Seq
                    ORDER BY InputOrdinal
                ) AS RowNum
            FROM #TempSensorData
        )
        INSERT INTO dbo.SensorDatas
        (
            JobId,
            DeviceId,
            Metric,
            Ts,
            Value,
            Seq
        )
        SELECT
            source.JobId,
            source.DeviceId,
            source.Metric,
            source.Ts,
            source.Value,
            source.Seq
        FROM Deduplicated AS source
        WHERE source.RowNum = 1
        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.SensorDatas AS target
                WITH (UPDLOCK, HOLDLOCK)
            WHERE target.DeviceId = source.DeviceId
              AND target.Metric = source.Metric
              AND target.Ts = source.Ts
              AND target.Seq = source.Seq
        );

        SELECT CONVERT(BIGINT, @@ROWCOUNT);
        """;
            using var command3 = new SqlCommand(sql3, connection, transaction);
            long inserted = (long)command3.ExecuteScalar()!;


            transaction.Commit();
            return new SensorImportResult(input.Count, (int)inserted, invalid, validItems.Count - (int)inserted);
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
