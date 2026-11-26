using Microsoft.EntityFrameworkCore;
using SpacedRepApi.Models.Domain;

namespace SpacedRepApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }

        public DbSet<StudyTopic> StudyTopics { get; set; }
        public DbSet<Revision> Revisions { get; set; }

        public DbSet<StudyFile> StudyFiles { get; set; }

        
    }
}
