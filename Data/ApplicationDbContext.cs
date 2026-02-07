using Microsoft.EntityFrameworkCore;
using projectbackend.Models;

namespace projectbackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<GpaRecord> GpaRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GpaRecord>()
                .HasOne(r => r.Student)
                .WithMany(s => s.GpaRecords)
                .HasForeignKey(r => r.StudentId);
        }
    }
}
