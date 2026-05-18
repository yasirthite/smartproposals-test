using System.ComponentModel.DataAnnotations;

namespace SmartProposalsApi.Models;

public class Role
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // Navigation property
    public ICollection<User> Users { get; set; } = new List<User>();
}

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string User = "User";
}