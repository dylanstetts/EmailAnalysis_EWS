using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Identity.Client;
using Newtonsoft.Json;

namespace EWSEmailAnalyzer.Services
{
    public class AuthenticationService
    {
        private readonly string _tenantId;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly HttpLogger _logger;
        private string? _accessToken;

        public AuthenticationService(string tenantId, string clientId, string clientSecret, HttpLogger logger)
        {
            _tenantId = tenantId;
            _clientId = clientId;
            _clientSecret = clientSecret;
            _logger = logger;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            try
            {
                var authority = $"https://login.microsoftonline.com/{_tenantId}";
                var scope = new[] { "https://outlook.office365.com/.default" };

                // Log the authentication request
                var requestInfo = new StringBuilder();
                requestInfo.AppendLine($"Authority: {authority}");
                requestInfo.AppendLine($"Client ID: {_clientId}");
                requestInfo.AppendLine($"Scope: {string.Join(", ", scope)}");
                
                _logger.LogRequest("POST", $"{authority}/oauth2/v2.0/token", requestInfo.ToString(), 
                    $"grant_type=client_credentials&client_id={_clientId}&client_secret=***&scope={scope[0]}");

                var app = ConfidentialClientApplicationBuilder
                    .Create(_clientId)
                    .WithClientSecret(_clientSecret)
                    .WithAuthority(new Uri(authority))
                    .Build();

                var result = await app.AcquireTokenForClient(scope).ExecuteAsync();
                _accessToken = result.AccessToken;

                // Log the response (without the actual token for security)
                var responseInfo = new StringBuilder();
                responseInfo.AppendLine($"Token Type: {result.TokenType}");
                responseInfo.AppendLine($"Expires On: {result.ExpiresOn}");
                responseInfo.AppendLine($"Access Token: ***[REDACTED]***");
                
                _logger.LogResponse(200, "Content-Type: application/json", responseInfo.ToString());

                return _accessToken;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Authentication failed: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        public string GetCachedToken()
        {
            return _accessToken ?? string.Empty;
        }
    }
}
