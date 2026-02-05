# WinForms Azure AD (MSAL) Sample

This sample demonstrates signing in with Microsoft Authentication Library (MSAL) in a .NET 6/7 Windows Forms app and displaying the acquired access token.

## Azure AD app registration

1. Go to **Azure portal > Microsoft Entra ID (Azure AD) > App registrations > New registration**.
2. Configure:
   - **Name**: `WinForms MSAL Sample`
   - **Supported account types**: choose your scenario (single tenant, multi-tenant).
3. After registration, note the **Application (client) ID** and **Directory (tenant) ID**.
4. In **Authentication**:
   - Enable **Mobile and desktop applications**.
   - Add a redirect URI, e.g.:
     - `http://localhost` (recommended for public client apps)
     - or `https://login.microsoftonline.com/common/oauth2/nativeclient`
5. In **API permissions**, add delegated permissions for Microsoft Graph:
   - `User.Read` (default in this sample)
   - Add more scopes as needed.

## Configure the app

Edit `App.config` and set the following values:

```xml
<add key="ClientId" value="YOUR_CLIENT_ID" />
<add key="TenantId" value="organizations" />
<add key="RedirectUri" value="http://localhost" />
<add key="Scopes" value="User.Read" />
```

- Set `TenantId` to a tenant GUID for single-tenant apps, or keep `organizations` for multi-tenant.
- Ensure the `RedirectUri` matches the value registered in Azure AD.

## Run

```bash
dotnet restore

dotnet run --project samples/winforms-azuread/WinFormsApp.csproj
```

Click **Sign in** to authenticate. The access token will appear in the UI after a successful sign-in.
