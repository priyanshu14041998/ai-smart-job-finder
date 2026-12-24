/** Turns an Axios error into a message for the user. The API answers with problem details (RFC 9457). */
export function getErrorMessage(error) {
  if (!error.response) return 'Cannot reach the server. Check your connection and try again.'
  if (error.response.status === 429) return 'Too many attempts. Please wait a minute and try again.'

  const problem = error.response.data
  const validationErrors = problem?.errors && Object.values(problem.errors).flat()
  return validationErrors?.[0] ?? problem?.detail ?? 'Something went wrong. Please try again.'
}
