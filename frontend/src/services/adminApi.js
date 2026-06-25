import api from './api'

export const eventTypesApi = {
  list: (params) => api.get('/admin/event-types', { params }),
  get: (id) => api.get(`/admin/event-types/${id}`),
  create: (data) => api.post('/admin/event-types', data),
  update: (id, data) => api.put(`/admin/event-types/${id}`, data),
  delete: (id) => api.delete(`/admin/event-types/${id}`),
}

export const themesApi = {
  list: (params) => api.get('/admin/themes', { params }),
  get: (id) => api.get(`/admin/themes/${id}`),
  create: (data) => api.post('/admin/themes', data),
  update: (id, data) => api.put(`/admin/themes/${id}`, data),
  delete: (id) => api.delete(`/admin/themes/${id}`),
}

export const templatesApi = {
  list: (params) => api.get('/admin/templates', { params }),
  get: (id) => api.get(`/admin/templates/${id}`),
  preview: (id) => api.get(`/admin/templates/${id}/preview`),
  create: (data) => api.post('/admin/templates', data),
  update: (id, data) => api.put(`/admin/templates/${id}`, data),
  delete: (id) => api.delete(`/admin/templates/${id}`),
  getSections: (id) => api.get(`/admin/templates/${id}/sections`),
  updateSections: (id, data) => api.put(`/admin/templates/${id}/sections`, data),
}
