using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovie.Data;

public class MvcMovieContext : DbContext
{
    public MvcMovieContext(DbContextOptions<MvcMovieContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movie { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Make sure Price column has precision (avoids EF warning for SQL Server)
        modelBuilder.Entity<Movie>()
            .Property(m => m.Price)
            .HasColumnType("decimal(18,2)");
    }
}
