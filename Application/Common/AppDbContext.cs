using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Common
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
    }
}