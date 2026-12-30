import api from './api.js'

const data = (promise) => promise.then((r) => r.data)

export const searchJobs = (params, signal) => data(api.get('/jobs', { params, signal }))
export const getJob = (id, signal) => data(api.get(`/jobs/${id}`, { signal }))
export const getFilters = (signal) => data(api.get('/jobs/filters', { signal }))
export const getSearchLinks = (params, signal) => data(api.get('/jobs/search-links', { params, signal }))
export const setSaved = (id, isSaved) => (isSaved ? api.put(`/jobs/${id}/saved`) : api.delete(`/jobs/${id}/saved`))
export const setApplication = (id, application) => api.put(`/jobs/${id}/application`, application)
export const removeApplication = (id) => api.delete(`/jobs/${id}/application`)

export const getDashboard = (signal) => data(api.get('/me/dashboard', { signal }))
export const getCompanies = (params, signal) => data(api.get('/me/companies', { params, signal }))
export const getPreferences = (signal) => data(api.get('/me/preferences', { signal }))
export const updatePreferences = (preferences) => data(api.put('/me/preferences', preferences))
