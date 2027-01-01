using i4twins.Infrastructure.Persistance;
using i4twins.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Channels;
using i4twins.Application;
using i4twins;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("sql") ?? throw new InvalidOperationException("Connection string 'sql' not found.");
builder.Services.AddDbContext<Appdbcontext>(x => x.UseSqlServer(connectionString));
builder.Services.AddSingleton(Channel.CreateBounded<ProcessingJob>(
        new BoundedChannelOptions(10)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        }));
builder.Services.AddScoped<EfImporter>();
builder.Services.AddScoped<EfImporter2>();
builder.Services.AddScoped<AggregateService>();
builder.Services.AddScoped<JsonlReader>();
builder.Services.AddScoped<RuleEvaluationService>();
builder.Services.AddScoped<SqlHightPerformanceImporter>();
builder.Services.AddHostedService<ReadingBackgroundService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/api/upload", async (IFormFile file, [FromServices]SqlHightPerformanceImporter sensorImporter, CancellationToken cancellationToken) =>
{
    var job = await FileHelper.FileToJob(file, app.Environment, cancellationToken);

    var res =await sensorImporter.ProcessAsync(job, cancellationToken);

    File.Delete(job.FilePath);

    return Results.Ok(res);

});

app.MapPost("/api/uploadAsync", async (IFormFile file, [FromServices] Channel<ProcessingJob> channel, CancellationToken cancellationToken) =>
{
    var job = await FileHelper.FileToJob(file, app.Environment, cancellationToken);

    await channel.Writer.WriteAsync(job, cancellationToken);

    return Results.Accepted($"/api/jobs/{job.Id}", new { JobId = job.Id, Status = "Queued" });
});

app.MapGet("/api/aggregates", async (string deviceId,string metric,DateTimeOffset from,DateTimeOffset to, int bucketSeconds, [FromServices] AggregateService aggregateService, CancellationToken cancellationToken) =>
{
    try
    {        
        var result = await aggregateService.Aggregate(deviceId,metric,from,to,bucketSeconds, cancellationToken);
        return Results.Ok(result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();


