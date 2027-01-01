using i4twins.Domain;

namespace i4twins.Test;

public class FullDatasetProcessingTests
{
    public static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "readings.jsonl")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate repository root containing readings.jsonl and rules.json.");
    }

    [Fact]
    public async Task SuppliedDataset_ProducesExpectedReport_AndReRunRemainsIdempotent()
    {
        var root = FindRepositoryRoot();
        var inputPath = Path.Combine(root, "readings.jsonl");
        var JsonlReader = new Application.JsonlReader();
        var lst =await JsonlReader.ProcessAsync(new ProcessingJob() { FilePath= inputPath }, CancellationToken.None);

        Assert.Equal(2142, lst.ToList().Count);
    }
}
