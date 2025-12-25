using LearningService.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LearningService.Data
{
    public class LearningDbContext : DbContext
    {
        public LearningDbContext(DbContextOptions<LearningDbContext> o) : base(o) { }

        public DbSet<Course> Courses => Set<Course>();
    }
}
