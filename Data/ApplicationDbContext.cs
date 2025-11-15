using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_ajgundrum.Models;

namespace Fall2025_Project3_ajgundrum.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Actor> Actors { get; set; }
    public DbSet<ActorMovie> ActorMovies { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ActorMovie>()
            .HasKey(am => am.Id);

        builder.Entity<ActorMovie>()
            .HasOne(am => am.Actor)
            .WithMany(a => a.ActorMovies)
            .HasForeignKey(am => am.ActorId);

        builder.Entity<ActorMovie>()
            .HasOne(am => am.Movie)
            .WithMany(m => m.ActorMovies)
            .HasForeignKey(am => am.MovieId);

        builder.Entity<ActorMovie>()
            .HasIndex(am => new { am.ActorId, am.MovieId })
            .IsUnique();
    }
}
