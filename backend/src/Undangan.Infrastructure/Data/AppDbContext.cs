using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Undangan.Application.Interfaces;
using Undangan.Domain.Entities;

namespace Undangan.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<EventType> EventTypes => Set<EventType>();
    public DbSet<Theme> Themes => Set<Theme>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<TemplateSection> TemplateSections => Set<TemplateSection>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<InvitationSection> InvitationSections => Set<InvitationSection>();
    public DbSet<RsvpResponse> RsvpResponses => Set<RsvpResponse>();
    public DbSet<GuestbookEntry> GuestbookEntries => Set<GuestbookEntry>();
    public DbSet<MediaFile> MediaFiles => Set<MediaFile>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Rename Identity tables
        builder.Entity<ApplicationUser>().ToTable("users");
        builder.Entity<IdentityRole<Guid>>().ToTable("roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");

        // Apply configurations
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Global query filter for soft-delete
        builder.Entity<Invitation>().HasQueryFilter(i => !i.IsDeleted);

        // Unique index on slug (only for non-null slugs)
        builder.Entity<Invitation>()
            .HasIndex(i => i.Slug)
            .IsUnique()
            .HasFilter("\"Slug\" IS NOT NULL");

        // JSONB columns for PostgreSQL
        builder.Entity<EventType>()
            .Property(e => e.Id).HasColumnType("uuid");
        builder.Entity<Theme>()
            .Property(e => e.ColorPaletteJson).HasColumnType("jsonb");
        builder.Entity<TemplateSection>()
            .Property(e => e.DefaultContentJson).HasColumnType("jsonb");
        builder.Entity<Invitation>()
            .Property(e => e.EventDataJson).HasColumnType("jsonb");
        builder.Entity<Invitation>()
            .Property(e => e.ThemeOverrideJson).HasColumnType("jsonb");
        builder.Entity<InvitationSection>()
            .Property(e => e.ContentJson).HasColumnType("jsonb");
    }

    public override int SaveChanges()
    {
        SetTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
