import { PublicClientApplication, type Configuration } from '@azure/msal-browser'
import { authEnabled } from './appConfig'

const env = import.meta.env

const tenantId = env.VITE_ENTRA_TENANT_ID?.trim()
const clientId = env.VITE_ENTRA_CLIENT_ID?.trim()

if (authEnabled && (!tenantId || !clientId))
  throw new Error('Set VITE_ENTRA_TENANT_ID and VITE_ENTRA_CLIENT_ID to enable Entra ID sign-in.')

export const msalScopes = (env.VITE_ENTRA_API_SCOPES ?? '')
  .split(',')
  .map((scope) => scope.trim())
  .filter(Boolean)

if (authEnabled && msalScopes.length === 0)
  throw new Error('Set VITE_ENTRA_API_SCOPES to the API scopes required by the admin page.')

const msalConfig: Configuration = {
  auth: {
    clientId: clientId ?? 'local-development',
    authority: tenantId
      ? `https://login.microsoftonline.com/${tenantId}`
      : 'https://login.microsoftonline.com/organizations',
    redirectUri: env.VITE_ENTRA_REDIRECT_URI?.trim() || window.location.origin,
  },
  cache: {
    cacheLocation: 'sessionStorage',
  },
}

export const msalInstance = new PublicClientApplication(msalConfig)
