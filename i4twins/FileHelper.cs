using i4twins.Domain;

namespace i4twins;

public class FileHelper
{
   public static async Task<ProcessingJob> FileToJob(IFormFile file,IHostEnvironment env,  CancellationToken cancellationToken)
    {
        //var uploadDirectory = Path.Combine(app.Environment.ContentRootPath, "uploads");
        //Directory.CreateDirectory(uploadDirectory);

        //var filePath = Path.Combine(uploadDirectory, $"{Guid.NewGuid():N}.jsonl");
        //await using var stream = File.Create(filePath);
        //await file.CopyToAsync(stream, cancellationToken);
        //stream.Close();


        var uploadDirectory = Path.Combine(env.ContentRootPath, "uploads");
        Directory.CreateDirectory(uploadDirectory);

        var filePath = Path.Combine(uploadDirectory, $"{Guid.NewGuid():N}.jsonl");
        await using var stream = File.Create(filePath);
        await file.CopyToAsync(stream, cancellationToken);
        stream.Close();

        return new() { Id = Guid.NewGuid(), FilePath = filePath };
    }
}
