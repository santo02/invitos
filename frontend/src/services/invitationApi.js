import api from './api';

// Public templates API (for users to browse)
export const templatesApi = {
  list: (eventType = null) => {
    const params = eventType ? `?eventType=${eventType}` : '';
    return api.get(`/templates${params}`).then(res => res.data);
  },
  get: (id) => api.get(`/templates/${id}`).then(res => res.data),
};

// Invitations API (authenticated user)
export const invitationsApi = {
  // Dashboard stats
  dashboard: () => api.get('/invitations/dashboard').then(res => res.data),

  // List user's invitations
  list: (params = {}) => {
    const query = new URLSearchParams(params).toString();
    return api.get(`/invitations${query ? '?' + query : ''}`).then(res => res.data);
  },

  // Get invitation details
  get: (id) => api.get(`/invitations/${id}`).then(res => res.data),

  // Create invitation from template
  create: (data) => api.post('/invitations', data).then(res => res.data),

  // Update invitation
  update: (id, data) => api.put(`/invitations/${id}`, data).then(res => res.data),

  // Delete invitation
  delete: (id) => api.delete(`/invitations/${id}`).then(res => res.data),

  // Publish invitation
  publish: (id) => api.post(`/invitations/${id}/publish`).then(res => res.data),

  // Unpublish invitation
  unpublish: (id) => api.post(`/invitations/${id}/unpublish`).then(res => res.data),

  // Slug check
  checkSlug: (id, slug) => api.get(`/invitations/${id}/slug/check`, { params: { slug } }).then(res => res.data),

  // Sections
  getSections: (id) => api.get(`/invitations/${id}/sections`).then(res => res.data),
  updateSection: (id, sectionId, data) => api.put(`/invitations/${id}/sections/${sectionId}`, data).then(res => res.data),
  reorderSections: (id, sections) => api.put(`/invitations/${id}/sections/reorder`, { sections }).then(res => res.data),

  // Media
  listMedia: (id) => api.get(`/invitations/${id}/media`).then(res => res.data),
  uploadMedia: (id, file, fileType = 'gallery', onProgress) => {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('fileType', fileType);
    return api.post(`/invitations/${id}/media/upload`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
      onUploadProgress: onProgress ? (e) => onProgress(Math.round((e.loaded * 100) / e.total)) : undefined,
    }).then(res => res.data);
  },
  deleteMedia: (id, mediaId) => api.delete(`/invitations/${id}/media/${mediaId}`).then(res => res.data),
  reorderMedia: (id, items) => api.put(`/invitations/${id}/media/reorder`, { items }).then(res => res.data),
};

// Public API (no auth required)
export const publicApi = {
  getBySlug: (slug) => api.get(`/public/${slug}`).then(res => res.data),
  getByPreviewToken: (token) => api.get(`/preview/${token}`).then(res => res.data),
  getMediaBySlug: (slug) => api.get(`/public/${slug}/media`).then(res => res.data),
  getMediaByPreviewToken: (token) => api.get(`/preview/${token}/media`).then(res => res.data),
  submitRsvp: (slug, data) => api.post(`/public/${slug}/rsvp`, data).then(res => res.data),
  submitGuestbook: (slug, data) => api.post(`/public/${slug}/guestbook`, data).then(res => res.data),
  getGuestbookPublic: (slug) => api.get(`/public/${slug}/guestbook`).then(res => res.data),
};

export const rsvpApi = {
  list: (invitationId, attendance) => api.get(`/invitations/${invitationId}/rsvps`, { params: { attendance } }).then(res => res.data),
  summary: (invitationId) => api.get(`/invitations/${invitationId}/rsvps/summary`).then(res => res.data),
  exportCsv: (invitationId) => api.get(`/invitations/${invitationId}/rsvps/export`, { responseType: 'blob' }).then(res => res.data),
};

export const guestbookApi = {
  list: (invitationId, status) => api.get(`/invitations/${invitationId}/guestbook`, { params: { status } }).then(res => res.data),
  delete: (invitationId, entryId) => api.delete(`/invitations/${invitationId}/guestbook/${entryId}`).then(res => res.data),
};

export const authApi = {
  me: () => api.get('/auth/me').then(res => res.data),
  changePassword: (data) => api.post('/auth/change-password', data).then(res => res.data),
  updateProfile: (data) => api.put('/auth/profile', data).then(res => res.data),
};

export default { templatesApi, invitationsApi, publicApi, rsvpApi, guestbookApi, authApi };
