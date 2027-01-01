using i4twins.Domain;
using Microsoft.EntityFrameworkCore;

namespace i4twins.Infrastructure.Persistance;

//add-migration init -s i4twins -p i4twins.Infrastructure.Persistance
public class Appdbcontext(DbContextOptions<Appdbcontext> options) : DbContext(options)
{
    public DbSet<SensorData> SensorDatas { get; private set; }
    public DbSet<ProcessingJob> ProcessingJobs { get; private set; }
    public DbSet<Rule> Rules { get; private set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SensorData>(entity =>
        {
            entity.HasIndex(x => new
            {
                x.DeviceId,
                x.Metric,
                x.Ts,
                x.Seq
            }).IsUnique();


            entity.Property(x => x.DeviceId).IsRequired();
            entity.Property(x => x.Metric).IsRequired();
        });
    }
}
