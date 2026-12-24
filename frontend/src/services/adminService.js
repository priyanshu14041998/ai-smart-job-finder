import api from './api.js'

export const getDashboard = (signal) => api.get('/admin/dashboard', { signal }).then((r) => r.data)

export const getUsers = ({ search, page, pageSize }, signal) =>
  api
    .get('/admin/users', { params: { search: search || undefined, page, pageSize }, signal })
    .then((r) => r.data)

export const setUserStatus = (id, isActive) => api.patch(`/admin/users/${id}/status`, { isActive })
