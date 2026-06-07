using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium.Entities;

[Table("Users")]
public class User
{
    [Key]
    public int UserId { get; set; }
    [MaxLength(100)]
    public string Username { get; set; }
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; }
    [MaxLength(100)]
    public string PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = [];
}
