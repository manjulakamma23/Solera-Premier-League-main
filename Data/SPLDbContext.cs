
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using Solera_Premier_League.Models;


namespace Solera_Premier_League.Data
{
    public class SPLDbContext : DbContext
    {
        public SPLDbContext(DbContextOptions<SPLDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Match> Matches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ TeamName should be unique
            modelBuilder.Entity<Team>()
                .HasIndex(t => t.TeamName)
                .IsUnique();

            // ✅ TeamHeadId should be unique
            modelBuilder.Entity<Team>()
                .HasIndex(t => t.TeamHeadId)
                .IsUnique();

            modelBuilder.Entity<Tournament>()
                 .HasIndex(t => t.Name)
                 .IsUnique();

            modelBuilder.Entity<Match>()
                .HasOne(m => m.Team1)
                .WithMany()
                .HasForeignKey(m => m.Team1Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.Team2)
                .WithMany()
                .HasForeignKey(m => m.Team2Id)
                .OnDelete(DeleteBehavior.Restrict);

           
            //modelBuilder.Entity<Player>()
            //    .HasOne(p => p.Team)
            //    .WithMany(t=>t.Players)
            //    .HasForeignKey(p => p.TeamId)
            //    .IsRequired(false);
        }

        //public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        //{
        //    Console.WriteLine(" SaveChangesAsync called");
        //    return base.SaveChangesAsync(cancellationToken);
        //}

    }
   
}



