using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patent> Patents => Set<Patent>();
        public DbSet<Applicant> Applicants => Set<Applicant>();
        public DbSet<Inventor> Inventors => Set<Inventor>();
        public DbSet<Technology> Technologies => Set<Technology>();
        public DbSet<PatentApplicant> PatentApplicants => Set<PatentApplicant>();
        public DbSet<PatentInventor> PatentInventors => Set<PatentInventor>();
        public DbSet<PatentTechnology> PatentTechnologies => Set<PatentTechnology>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PatentApplicant>()
                .HasKey(pa => new { pa.PatentId, pa.ApplicantId });

            modelBuilder.Entity<PatentInventor>()
                .HasKey(pi => new { pi.PatentId, pi.InventorId });

            modelBuilder.Entity<PatentTechnology>()
                .HasKey(pt => new { pt.PatentId, pt.TechnologyId });
        }
    }
}