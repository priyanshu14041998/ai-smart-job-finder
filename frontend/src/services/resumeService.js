import api from './api.js'
import { saveBlob } from '../utils/download.js'

export const MAX_FILE_SIZE = 5 * 1024 * 1024

export const getResumes = (signal) => api.get('/resumes', { signal }).then((r) => r.data)
export const getResume = (id, signal) => api.get(`/resumes/${id}`, { signal }).then((r) => r.data)
export const analyzeResume = (id) => api.post(`/resumes/${id}/analyze`).then((r) => r.data)
export const deleteResume = (id) => api.delete(`/resumes/${id}`)

export function uploadResume(file) {
  const form = new FormData()
  form.append('file', file)
  return api.post('/resumes', form).then((r) => r.data)
}

/** Goes through Axios instead of a plain link, because the request needs the access token. */
export async function downloadResume(id, fileName) {
  const { data } = await api.get(`/resumes/${id}/file`, { responseType: 'blob' })
  saveBlob(data, fileName)
}
