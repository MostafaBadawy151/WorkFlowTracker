using Microsoft.EntityFrameworkCore;
using WorkflowTracker.Models;

namespace WorkflowTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        public DbSet<Workflow> Workflows => Set<Workflow>();
        public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
        public DbSet<Process> Processes => Set<Process>();
        public DbSet<ProcessStep> ProcessSteps => Set<ProcessStep>();
        public DbSet<ValidationLog> ValidationLogs => Set<ValidationLog>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Workflow>().HasMany(w => w.Steps).WithOne().HasForeignKey(s => s.WorkflowId).OnDelete(DeleteBehavior.Cascade);
            mb.Entity<Process>().HasMany(p => p.Steps).WithOne().HasForeignKey(s => s.ProcessId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
