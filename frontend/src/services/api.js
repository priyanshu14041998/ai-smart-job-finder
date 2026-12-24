import axios from 'axios'

// The access token lives only in memory. A page reload gets a new one through the HttpOnly refresh cookie.
let accessToken = null
let onSessionExpired = () => {}
let pendingRefresh = null

export const setAccessToken = (token) => {
  accessToken = token
}
export const setSessionExpiredHandler = (handler) => {
  onSessionExpired = handler
}

const api = axios.create({ baseURL: '/api' })

api.interceptors.request.use((config) => {
  if (accessToken) config.headers.Authorization = `Bearer ${accessToken}`
  return config
})

/** Concurrent callers share one request. */
export function refreshSession() {
  pendingRefresh ??= axios
    .post('/api/auth/refresh')
    .then(({ data }) => {
      setAccessToken(data.accessToken)
      return data
    })
    .finally(() => {
      pendingRefresh = null
    })
  return pendingRefresh
}

const NO_REFRESH = ['/auth/login', '/auth/register', '/auth/logout']

api.interceptors.response.use(undefined, async (error) => {
  const { config, response } = error
  if (response?.status !== 401 || config.isRetry || NO_REFRESH.includes(config.url)) throw error

  try {
    await refreshSession()
  } catch (refreshError) {
    // Only a clear "no" ends the session; a network problem must not sign the user out.
    if (refreshError.response?.status === 401) {
      setAccessToken(null)
      onSessionExpired()
    }
    throw refreshError
  }
  return api({ ...config, isRetry: true })
})

export default api
