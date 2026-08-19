using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.Text.Json;
using ViewModel;

namespace UI.Helpers
{
    public class ReserverTokenAuthenticationStateProvider : AuthenticationStateProvider
    {
        private const string TokenKey = "authTokenSessionManRev";
        private const string TokenExpiryKey = "authTokenSessionManRevExpiry";
        private const string StudentKey = "authenticatedStudentSessionManRev";

        private readonly ILocalStorageService storage;
        private readonly IJSRuntime _jsRuntime;
        //private readonly AuthConsumer _consumer;
        public ReserverTokenAuthenticationStateProvider(ILocalStorageService storage, IJSRuntime jsRuntime/*, AuthConsumer consumer*/)
        {
            this.storage = storage;
            this._jsRuntime = jsRuntime;
            //_consumer = consumer;
        }

        public async Task SetTokenAsync(string? token, DateTime expiry = default)
        {
            if (token == null)
            {
                await ClearAuthenticationAsync();
            }
            else
            {
                var tokenExpiry = expiry == default
                    ? GetExpiryFromToken(token)
                    : expiry.ToUniversalTime();

                await storage.SetItemAsync(TokenKey, token);
                await storage.SetItemAsync(TokenExpiryKey, tokenExpiry.ToString("O"));
            }
        }

        public async Task SetAuthenticationAsync(AuthenticationViewModel authentication)
        {
            await SetTokenAsync(authentication.Token);
            await storage.SetItemAsync(StudentKey, authentication);

            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public async Task<AuthenticationViewModel?> GetStudentAsync()
        {
            var token = await GetTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }

            return await storage.GetItemAsync<AuthenticationViewModel>(StudentKey);
        }

        public async Task ClearAuthenticationAsync()
        {
            await storage.RemoveItemAsync(TokenKey);
            await storage.RemoveItemAsync(TokenExpiryKey);
            await storage.RemoveItemAsync(StudentKey);

            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())))
            );
        }

        public async Task<string> GetTokenAsync(bool validate = false)
        {
            var expiry = await storage.GetItemAsync<string>(TokenExpiryKey);
            if (DateTime.TryParse(expiry, out var parsedExpiry))
            {
                if (parsedExpiry.ToUniversalTime() > DateTime.UtcNow)
                {
                    var storage_token = await storage.GetItemAsync<string>(TokenKey);
                    return storage_token ?? string.Empty;
                    //if (validate)
                    //{
                    //    var user = await _consumer.ValidateToken(storage_token);
                    //    if (user.HasErrors || user.Data == null || string.IsNullOrEmpty(user.Data.EmpNum))
                    //    {
                    //        await SetTokenAsync(null);
                    //        return "";
                    //    }
                    //    else
                    //    {
                    //        return storage_token;
                    //    }
                    //}
                    //else
                    //{
                    //    return storage_token;

                    //}
                }
                else
                {
                    await ClearAuthenticationAsync();
                }
            }
            else if (!string.IsNullOrWhiteSpace(expiry))
            {
                await ClearAuthenticationAsync();
            }
            return "";
        }

        private static DateTime GetExpiryFromToken(string token)
        {
            try
            {
                var payload = token.Split('.')[1]
                    .Replace('_', '/')
                    .Replace('-', '+');

                payload = payload.PadRight(payload.Length + ((4 - payload.Length % 4) % 4), '=');
                var json = JsonDocument.Parse(Convert.FromBase64String(payload));

                if (json.RootElement.TryGetProperty("exp", out var expiryElement)
                    && expiryElement.TryGetInt64(out var expirySeconds))
                {
                    return DateTimeOffset.FromUnixTimeSeconds(expirySeconds).UtcDateTime;
                }
            }
            catch
            {
                // The API remains responsible for validating the token.
            }

            return DateTime.UtcNow.AddDays(5);
        }
        private async Task<IEnumerable<Claim>> ParseClaimsFromJwt(string jwt)
        {
            var payload = jwt.Split('.')[1];
            var jsonBytes = await ParseBase64WithoutPaddingAsync(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
            return keyValuePairs.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString()));
        }

        private async Task<byte[]> ParseBase64WithoutPaddingAsync(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            // New Validation
            base64 = base64.Replace('_', '/').Replace("-", "+");
            try
            {
                return Convert.FromBase64String(base64);
            }
            catch
            {
                await ClearAuthenticationAsync();
                return Array.Empty<byte>();
            }
        }
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await GetTokenAsync(true);
            var identity = string.IsNullOrEmpty(token)
                ? new ClaimsIdentity()
                : new ClaimsIdentity(await ParseClaimsFromJwt(token), "jwt");
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
    }
}
