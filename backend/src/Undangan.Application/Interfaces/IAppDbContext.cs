using Microsoft.EntityFrameworkCore;
using Undangan.Domain.Entities;

namespace Undangan.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<EventType> EventTypes { get; }
    DbSet<Theme> Themes { get; }
    DbSet<Template> Templates { get; }
    DbSet<TemplateSection> TemplateSections { get; }
    DbSet<Invitation> Invitations { get; }
    DbSet<InvitationSection> InvitationSections { get; }
    DbSet<RsvpResponse> RsvpResponses { get; }
    DbSet<GuestbookEntry> GuestbookEntries { get; }
    DbSet<MediaFile> MediaFiles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
