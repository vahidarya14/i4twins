using i4twins.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

namespace i4twins.Application;

public sealed class ReadingBackgroundService(Channel<ProcessingJob> channel, IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        await foreach (var job in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();

                var processor = scope.ServiceProvider.GetRequiredService<EfImporter2>();


                await processor.ProcessAsync(job, stoppingToken);

                //$"Job {job.JobId} processed successfully"

                File.Delete(job.FilePath);
            }
            catch (Exception ex)
            {
                //$"Processing job {job.JobId} failed"
            }
        }




    }
}
