import { useCallback, useState } from 'react'
import { InteractionRequiredAuthError } from '@azure/msal-browser'
import { MsalProvider, useMsal } from '@azure/msal-react'
import { BookOpen, LogIn, ShieldCheck } from 'lucide-react'
import { AdminPage } from './App'
import { msalInstance, msalScopes } from './auth'

function EntraAdmin() {
  return (
    <MsalProvider instance={msalInstance}>
      <SignedInAdmin />
    </MsalProvider>
  )
}

function SignedInAdmin() {
  const { instance, accounts } = useMsal()
  const [authenticationError, setAuthenticationError] = useState('')
  const account = instance.getActiveAccount() ?? accounts[0]

  const signIn = useCallback(async () => {
    setAuthenticationError('')
    try {
      const result = await instance.loginPopup({ scopes: msalScopes })
      instance.setActiveAccount(result.account)
    } catch (error) {
      setAuthenticationError(getErrorMessage(error))
    }
  }, [instance])

  const signOut = useCallback(async () => {
    setAuthenticationError('')
    try {
      await instance.logoutPopup({ account })
    } catch (error) {
      setAuthenticationError(getErrorMessage(error))
    }
  }, [account, instance])

  const getAccessToken = useCallback(async () => {
    if (!account) return undefined

    try {
      const result = await instance.acquireTokenSilent({ account, scopes: msalScopes })
      return result.accessToken
    } catch (error) {
      if (!(error instanceof InteractionRequiredAuthError)) throw error
      const result = await instance.acquireTokenPopup({ account, scopes: msalScopes })
      return result.accessToken
    }
  }, [account, instance])

  if (!account) {
    return (
      <main className="signin-shell">
        <div className="signin-card">
          <div className="brand-mark"><BookOpen size={22} /></div>
          <p className="eyebrow">AUTHOR STUDIO</p>
          <h1>Welcome back</h1>
          <p className="muted">Sign in with your organization account to manage author profiles.</p>
          {authenticationError && <p className="signin-error" role="alert">{authenticationError}</p>}
          <button className="button button-primary signin-button" onClick={() => void signIn()}>
            <LogIn size={17} /> Continue with Microsoft
          </button>
          <div className="secure-note"><ShieldCheck size={15} /> Protected by Microsoft Entra ID</div>
        </div>
      </main>
    )
  }

  return (
    <AdminPage
      getAccessToken={getAccessToken}
      onSignOut={() => void signOut()}
      authenticationError={authenticationError}
    />
  )
}

function getErrorMessage(error: unknown) {
  return error instanceof Error ? error.message : 'Sign-in failed. Please try again.'
}

export default EntraAdmin
