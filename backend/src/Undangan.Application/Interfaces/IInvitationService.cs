using Undangan.Application.DTOs.Invitations;

namespace Undangan.Application.Interfaces;

public interface IInvitationService
{
    Task<InvitationDetailDto> CreateFromTemplateAsync(Guid userId, CreateInvitationRequest request);
    Task<List<InvitationListItemDto>> GetUserInvitationsAsync(Guid userId, string? status = null, int page = 1, int pageSize = 12);
    Task<InvitationDetailDto?> GetInvitationByIdAsync(Guid userId, Guid invitationId);
    Task<InvitationDetailDto?> GetInvitationBySlugAsync(string slug);
    Task<InvitationDetailDto?> GetInvitationByPreviewTokenAsync(string token);
    Task<InvitationDetailDto> UpdateInvitationAsync(Guid userId, Guid invitationId, UpdateInvitationRequest request);
    Task DeleteInvitationAsync(Guid userId, Guid invitationId);
    Task<UserDashboardStatsDto> GetUserDashboardStatsAsync(Guid userId);
    Task<List<InvitationSectionDto>> GetSectionsAsync(Guid userId, Guid invitationId);
    Task<InvitationSectionDto> UpdateSectionAsync(Guid userId, Guid invitationId, Guid sectionId, UpdateSectionRequest request);
    Task ReorderSectionsAsync(Guid userId, Guid invitationId, ReorderSectionsRequest request);
    Task PublishInvitationAsync(Guid userId, Guid invitationId);
    Task UnpublishInvitationAsync(Guid userId, Guid invitationId);
}
