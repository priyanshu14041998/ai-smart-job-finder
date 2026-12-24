import api from './api.js'
import { saveBlob } from '../utils/download.js'

const get = (path) => (signal) => api.get(`/admin/${path}`, { signal }).then((r) => r.data)
const getPage = (path) => (params, signal) => api.get(`/admin/${path}`, { params, signal }).then((r) => r.data)

export const getDashboard = get('dashboard')
export const getReports = get('reports')
export const getCategories = get('categories')
export const getJobSources = get('job-sources')
export const getUsers = getPage('users')
export const getCompanies = getPage('companies')
export const getJobs = getPage('jobs')
export const getResumes = getPage('resumes')

export const setUserStatus = (id, isActive) => api.patch(`/admin/users/${id}/status`, { isActive })
export const saveCompany = (id, company) => (id ? api.put(`/admin/companies/${id}`, company) : api.post('/admin/companies', company))
export const saveCategory = (id, category) => (id ? api.put(`/admin/categories/${id}`, category) : api.post('/admin/categories', category))
export const setJobSourceEnabled = (id, isEnabled) => api.patch(`/admin/job-sources/${id}`, { isEnabled })
export const syncJobs = () => api.post('/admin/job-sources/sync').then((r) => r.data)
export const createJob = (job) => api.post('/admin/jobs', job)
export const setJobHidden = (id, isHidden) => api.patch(`/admin/jobs/${id}`, { isHidden })

export async function downloadResume(id, fileName) {
  const { data } = await api.get(`/admin/resumes/${id}/file`, { responseType: 'blob' })
  saveBlob(data, fileName)
}
