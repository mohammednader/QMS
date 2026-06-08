using Microsoft.EntityFrameworkCore;
using QueingService.Models;

namespace QueingService.Data;

public class QueueDbContext : DbContext
{
    public QueueDbContext(DbContextOptions<QueueDbContext> options) : base(options) { }

    public DbSet<Queue> Queues => Set<Queue>();
    public DbSet<QueueWindow> QueueWindows => Set<QueueWindow>();
    public DbSet<QueuePatient> QueuePatients => Set<QueuePatient>();
    public DbSet<QueueStatus> QueueStatuses => Set<QueueStatus>();
    public DbSet<QueueRequestType> QueueRequestTypes => Set<QueueRequestType>();
    public DbSet<QueuePatientLog> QueuePatientLogs => Set<QueuePatientLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Queue>(e =>
        {
            e.HasKey(x => x.id);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.NameAr).HasMaxLength(200);
        });

        modelBuilder.Entity<QueueWindow>(e =>
        {
            e.HasKey(x => x.id);
            e.HasOne(x => x.Queue).WithMany(q => q.Windows)
             .HasForeignKey(x => x.QueueId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QueuePatient>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.RandomId).HasMaxLength(20);
            e.HasOne(x => x.Queue).WithMany()
             .HasForeignKey(x => x.QueueId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<QueueStatus>(e =>
        {
            e.HasKey(x => x.id);
            e.HasOne(x => x.Queue).WithMany(q => q.Statuses)
             .HasForeignKey(x => x.QueueId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QueueRequestType>(e =>
        {
            e.HasKey(x => x.id);
            e.HasOne(x => x.Queue).WithMany(q => q.RequestTypes)
             .HasForeignKey(x => x.QueueId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QueuePatientLog>(e =>
        {
            e.HasKey(x => x.Id);
        });
    }
}
