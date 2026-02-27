using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryMaterialApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int PublishYear { get; set; }
        public string? ISBN { get; set; }
        public int QuantityInStock { get; set; }
        
        public ICollection<Author> Authors { get; set; } = new List<Author>();
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string AuthorsString => string.Join(", ", Authors.Select(a => $"{a.FirstName} {a.LastName}"));

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string GenresString => string.Join(", ", Genres.Select(g => g.Name));
    }

    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public string? Country { get; set; }
        
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=library.db");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Book
            modelBuilder.Entity<Book>().HasKey(b => b.Id);
            modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Book>().Property(b => b.ISBN).HasMaxLength(20);

            // Author
            modelBuilder.Entity<Author>().HasKey(a => a.Id);
            modelBuilder.Entity<Author>().Property(a => a.FirstName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Author>().Property(a => a.LastName).IsRequired().HasMaxLength(100);

            // Genre
            modelBuilder.Entity<Genre>().HasKey(g => g.Id);
            modelBuilder.Entity<Genre>().Property(g => g.Name).IsRequired().HasMaxLength(100);

            // Relationships Many-to-Many (EF Core automatically creates intermediary tables)
            modelBuilder.Entity<Book>()
                .HasMany(b => b.Authors)
                .WithMany(a => a.Books);

            modelBuilder.Entity<Book>()
                .HasMany(b => b.Genres)
                .WithMany(g => g.Books);
        }
    }
}
