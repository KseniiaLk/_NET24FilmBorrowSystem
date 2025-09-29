using _NET24FilmBorrowSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace _NET24FilmBorrowSystem.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<UserMovies> UserMovies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          var userEntity = modelBuilder.Entity<User>();
            userEntity.ToTable("Kunder")
                .Property(u => u.Name)
                .HasColumnName("Username")
                .IsRequired();
            //userEntity.Property(u => u.Name);
                

        }

    }
}
