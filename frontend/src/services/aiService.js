import api from './api.js'
import { saveBlob } from '../utils/download.js'

const data = (promise) => promise.then((r) => r.data)

export const getTailoredResumes = (signal) => data(api.get('/tailored-resumes', { signal }))
export const getTailoredResume = (id, signal) => data(api.get(`/tailored-resumes/${id}`, { signal }))
export const createTailoredResume = (target) => data(api.post('/tailored-resumes', target))
export const answerQuestions = (id, answers) => data(api.post(`/tailored-resumes/${id}/answers`, { answers }))
export const confirmTailoredResume = (id) => data(api.post(`/tailored-resumes/${id}/confirm`))
export const deleteTailoredResume = (id) => api.delete(`/tailored-resumes/${id}`)

export async function downloadTailoredPdf(id, fileName) {
  saveBlob(await data(api.get(`/tailored-resumes/${id}/pdf`, { responseType: 'blob' })), fileName)
}

export const getConversations = (signal) => data(api.get('/assistant/conversations', { signal }))
export const getConversation = (id, signal) => data(api.get(`/assistant/conversations/${id}`, { signal }))
export const sendMessage = (message) => data(api.post('/assistant/conversations', message))
