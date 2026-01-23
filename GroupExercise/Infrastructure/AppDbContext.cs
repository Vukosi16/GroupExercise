using GroupExercise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GroupExercise.Infrastructure
{
    public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
    {
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<ProficiencyLevel> ProficiencyLevels => Set<ProficiencyLevel>();

    }
}
