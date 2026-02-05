using System;
using System.Configuration;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Identity.Client;

namespace WinFormsApp;

public sealed class Form1 : Form
{
    private readonly Button _signInButton = new();
    private readonly TextBox _statusTextBox = new();
    private readonly TextBox _tokenTextBox = new();
    private IPublicClientApplication? _pca;
    private string[] _scopes = Array.Empty<string>();

    public Form1()
    {
        Text = "MSAL WinForms Azure AD Sample";
        Size = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;

        _signInButton.Text = "Sign in";
        _signInButton.Location = new Point(20, 20);
        _signInButton.Size = new Size(120, 40);
        _signInButton.Click += async (_, _) => await SignInAsync();

        _statusTextBox.Location = new Point(160, 20);
        _statusTextBox.Size = new Size(700, 40);
        _statusTextBox.ReadOnly = true;

        _tokenTextBox.Location = new Point(20, 80);
        _tokenTextBox.Size = new Size(840, 460);
        _tokenTextBox.Multiline = true;
        _tokenTextBox.ScrollBars = ScrollBars.Vertical;
        _tokenTextBox.ReadOnly = true;

        Controls.Add(_signInButton);
        Controls.Add(_statusTextBox);
        Controls.Add(_tokenTextBox);

        InitializeMsal();
    }

    private void InitializeMsal()
    {
        var clientId = ConfigurationManager.AppSettings["ClientId"];
        var tenantId = ConfigurationManager.AppSettings["TenantId"];
        var redirectUri = ConfigurationManager.AppSettings["RedirectUri"];
        var scopesValue = ConfigurationManager.AppSettings["Scopes"] ?? "User.Read";

        if (string.IsNullOrWhiteSpace(clientId))
        {
            _statusTextBox.Text = "ClientId is missing. Update App.config.";
            return;
        }

        if (string.IsNullOrWhiteSpace(redirectUri))
        {
            _statusTextBox.Text = "RedirectUri is missing. Update App.config.";
            return;
        }

        _scopes = scopesValue.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var authorityTenant = string.IsNullOrWhiteSpace(tenantId) ? "organizations" : tenantId;

        _pca = PublicClientApplicationBuilder
            .Create(clientId)
            .WithAuthority(AzureCloudInstance.AzurePublic, authorityTenant)
            .WithRedirectUri(redirectUri)
            .Build();
    }

    private async Task SignInAsync()
    {
        if (_pca is null || _scopes.Length == 0)
        {
            _statusTextBox.Text = "MSAL is not configured.";
            return;
        }

        try
        {
            _statusTextBox.Text = "Signing in...";
            var result = await _pca.AcquireTokenInteractive(_scopes).ExecuteAsync();
            _statusTextBox.Text = $"Signed in as: {result.Account?.Username}";
            _tokenTextBox.Text = result.AccessToken;
        }
        catch (MsalException ex)
        {
            _statusTextBox.Text = $"Sign-in failed: {ex.ErrorCode}";
            _tokenTextBox.Text = ex.ToString();
        }
        catch (Exception ex)
        {
            _statusTextBox.Text = "Unexpected error during sign-in.";
            _tokenTextBox.Text = ex.ToString();
        }
    }
}
