using Shared.UI;
using UI.Helpers;
using UI.HttpClientServices;
using ViewModel;

namespace UI.DataConsumers
{
    public class AuthConsumer
    {
        private readonly ApiService _apiService;

        public AuthConsumer(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<APIReturn<AuthenticationViewModel>> Login(LoginViewModel loginViewModel)
        {
            return await _apiService.httpClient
                .PostExternalJsonAsync<AuthenticationViewModel, LoginViewModel>(
                    "api/Auth/Login",
                    loginViewModel
                );
        }
    }
}
