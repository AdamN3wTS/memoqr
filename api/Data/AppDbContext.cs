using api.Models;
using Microsoft.EntityFrameworkCore;
namespace api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<User> Users {get;set;}
        public DbSet<RefreshToken> RefreshTokens {get;set;}
        public DbSet<UserAgent> UserAgents {get;set;}
        public DbSet<PartyEvent> PartyEvents {get;set;}
        public DbSet<Media> Medias {get;set;}
        public DbSet<Package> Packages {get;set;}
        public DbSet<Purchase> Purchases {get;set;}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // TODO
        }

    }
}