using Microsoft.AspNetCore.Identity;

namespace Undangan.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
}
