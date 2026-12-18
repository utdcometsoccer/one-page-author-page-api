# Author Studio

A Vite, React, and TypeScript admin UI for editing Author records and their books through the existing Azure Functions API.

## Local development

1. Copy `.env.example` to `.env.local` and set the API URL and Entra application settings.
2. Start the Functions API on `http://localhost:7071`.
3. Run `npm install` and `npm run dev`.

The Vite development server proxies `/api` to the local Functions host. Configure the Entra application with `http://localhost:5173` as a single-page application redirect URI and grant the API `Author.Read` and `Author.Write` delegated scopes.

To disable MSAL locally, set `VITE_ENABLE_ENTRA_AUTH=false` and set `ADMIN_AUTH_DISABLED=true` in the local Functions settings. The Functions API accepts this override only in the Development environment. The frontend refuses to run with authentication disabled in production, and the server independently refuses the development override outside Development.

## Production

Set `VITE_API_BASE_URL`, `VITE_ENTRA_TENANT_ID`, `VITE_ENTRA_CLIENT_ID`, `VITE_ENTRA_REDIRECT_URI`, and `VITE_ENTRA_API_SCOPES` for the deployment. Keep `VITE_ENABLE_ENTRA_AUTH=true`. The API validates Entra access tokens and requires `Author.Read` for listing/viewing author data and `Author.Write` for changes.

Run `npm run build` to type-check and create the static site in `dist/`.
