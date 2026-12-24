import { useCallback, useEffect, useMemo, useState } from 'react'
import { refreshSession, setAccessToken, setSessionExpiredHandler } from '../services/api.js'
import * as authService from '../services/authService.js'
import { AuthContext } from './AuthContext.js'

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null)
  const [isLoading, setIsLoading] = useState(true)

  useEffect(() => {
    setSessionExpiredHandler(() => setUser(null))
    refreshSession()
      .then((session) => setUser(session.user))
      .catch(() => {}) // Not signed in.
      .finally(() => setIsLoading(false))
  }, [])

  const startSession = useCallback((session) => {
    setAccessToken(session.accessToken)
    setUser(session.user)
  }, [])

  const login = useCallback(
    async (credentials) => startSession(await authService.login(credentials)),
    [startSession],
  )
  const register = useCallback(
    async (details) => startSession(await authService.register(details)),
    [startSession],
  )
  // Throws when the server cannot be reached: the cookie would still be valid, so the user is not signed out yet.
  const logout = useCallback(async () => {
    await authService.logout()
    setAccessToken(null)
    setUser(null)
  }, [])

  const value = useMemo(
    () => ({ user, isLoading, login, register, logout }),
    [user, isLoading, login, register, logout],
  )
  return <AuthContext value={value}>{children}</AuthContext>
}
