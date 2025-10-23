using Microsoft.EntityFrameworkCore;
using Surveys.Configuring;
using Surveys.Entities;

namespace Surveys.Infrastructure
{
    public  class AppDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=mahdire82\SQLEXPRESS; Initial Catalog = Survey; Integrated Security = True; Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfing());
            modelBuilder.ApplyConfiguration(new VoteConfing());
            modelBuilder.ApplyConfiguration(new SurveyConfig());
            modelBuilder.ApplyConfiguration(new QuestionConfig());
            modelBuilder.ApplyConfiguration(new OptionConfig());
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Vote> Votes { get; set; }
        public DbSet<Question> questions { get; set; }
        public DbSet<Option> options { get; set; }
        public DbSet<Survey> Surveys { get; set; }
    }
}
