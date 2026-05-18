using Microsoft.EntityFrameworkCore;
using SmartProposalsApi.Models;

namespace SmartProposalsApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure Role entity
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
        });
        
        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PasswordHash).IsRequired();
            
            // Configure relationship with Role
            entity.HasOne(u => u.Role)
                  .WithMany(r => r.Users)
                  .HasForeignKey(u => u.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Seed default roles with static GUIDs
        var adminRoleId = new Guid("11111111-1111-1111-1111-111111111111");
        var userRoleId = new Guid("22222222-2222-2222-2222-222222222222");
        var webEngineersAdminId = new Guid("44444444-4444-4444-4444-444444444444");
        var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = adminRoleId, Name = RoleNames.Admin, CreatedAt = seedDate },
            new Role { Id = userRoleId, Name = RoleNames.User, CreatedAt = seedDate }
        );
        
        // Seed default admin user and remove any others
        modelBuilder.Entity<User>().HasData(
            new User 
            { 
                Id = webEngineersAdminId,
                Email = "admin@webengineers.co.in",
                Name = "WebEngineers Admin",
                PasswordHash = "$2a$11$9fq4Mlq6zrEIziz1D5rwxeilxKlcCod3pQVOBokDgIZL08OLU8Ccm", // Pre-hashed for "Admin@2019$"
                RoleId = adminRoleId,
                CreatedAt = seedDate,
                IsActive = true
            }
        );
    }
}