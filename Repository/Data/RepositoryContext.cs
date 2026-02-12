using Microsoft.EntityFrameworkCore;
using Models.Entities;
namespace Repository.Data;

public class RepositoryContext : DbContext {
    public RepositoryContext (DbContextOptions<RepositoryContext> options) : base(options) {

    }
    public DbSet<User> Users { get; set; }
    public DbSet<BlogPost> BlogPosts { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating (ModelBuilder modelBuilder) {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username).IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name).IsUnique();

        // many to many
        modelBuilder.Entity<BlogPost>()
            .HasMany(p => p.Categories)
            .WithMany(c => c.BlogPosts);

        // delete a user deletes their posts, and deleting a post deletes its comments
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.BlogPost)
            .WithMany(p => p.Comments)
            .OnDelete(DeleteBehavior.Cascade);


        // manually delete comments before deleting user to avoid cycle
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany(u => u.Comments)
            .OnDelete(DeleteBehavior.Restrict);
    }
}