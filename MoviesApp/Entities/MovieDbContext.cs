using Microsoft.EntityFrameworkCore;
using MoviesApp.Entities;

namespace MoviesApp.Entities
{
    public class MovieDbContext : DbContext
    {
        public MovieDbContext(DbContextOptions<MovieDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData
                (
                new Movie() { MovieId = 1, Name = "Movie1", Year = 1888, Rating = 1 },
                new Movie() { MovieId = 2, Name = "Movie2", Year = 1999, Rating = 5 },
                new Movie() { MovieId = 3, Name = "Movie3", Year = 2121, Rating = 3 }
                );
        }
    }
}