import api from './api.js'

export const login = (credentials) => api.post('/auth/login', credentials).then((r) => r.data)
export const register = (details) => api.post('/auth/register', details).then((r) => r.data)
export const logout = () => api.post('/auth/logout')
