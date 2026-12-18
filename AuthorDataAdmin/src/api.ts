const configuredApiBase = import.meta.env.VITE_API_BASE_URL?.trim()
const apiBase = (configuredApiBase || '/api').replace(/\/+$/, '')

export async function apiRequest<T>(
  path: string,
  accessToken?: string,
  options: RequestInit = {},
): Promise<T> {
  const headers = new Headers(options.headers)
  if (options.body && !headers.has('Content-Type'))
    headers.set('Content-Type', 'application/json')
  if (accessToken)
    headers.set('Authorization', `Bearer ${accessToken}`)

  const response = await fetch(`${apiBase}${path}`, { ...options, headers })
  if (!response.ok) {
    let detail = `Request failed (${response.status} ${response.statusText}).`
    try {
      const body: unknown = await response.json()
      if (body && typeof body === 'object' && 'error' in body && typeof body.error === 'string')
        detail = body.error
    } catch {
      // Keep the HTTP status message when the response is not JSON.
    }
    throw new Error(detail)
  }

  return response.json() as Promise<T>
}
