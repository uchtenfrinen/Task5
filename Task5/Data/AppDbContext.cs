using Microsoft.EntityFrameworkCore;

namespace Task5.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("users");
            user.HasKey(item => item.Id);
            user.Property(item => item.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();
            user.Property(item => item.Name)
                .HasColumnName("name");
            user.Property(item => item.Email)
                .HasColumnName("email");
            user.Property(item => item.PasswordHash)
                .HasColumnName("password_hash");
            user.Property(item => item.Status)
                .HasColumnName("status");
            user.Property(item => item.LastLoginAt)
                .HasColumnName("last_login_at");
            user.Property(item => item.CreatedAt)
                .HasColumnName("created_at");
            user.Property(item => item.ConfirmToken)
                .HasColumnName("confirm_token");
        });
    }
}