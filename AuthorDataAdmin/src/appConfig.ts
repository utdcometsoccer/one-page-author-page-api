const env = import.meta.env

export const authEnabled = env.VITE_ENABLE_ENTRA_AUTH !== 'false'

if (!authEnabled && !import.meta.env.DEV)
  throw new Error('Entra ID authentication can only be disabled in local development.')
