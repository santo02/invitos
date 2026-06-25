using Undangan.Domain.Entities;

namespace Undangan.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
    DateTime GetExpiration();
}
