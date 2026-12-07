using Microsoft.AspNetCore.Authentication.BearerToken;
using PaaPindenBlazor.DTOs;

namespace PaaPindenBlazor.Services
{
    public class IdentityAPIService : IIdentityAPIService
    {
        private readonly SessionService _sessionService;
        private readonly IHttpClientFactory _httpClientFactory;

        private LoginModel? _loginModel;
        private string? _errorMessage;
        public string? ErrorMessage { get { return _errorMessage; } }
        private bool _isBusy;
        public bool IsBusy { get { return _isBusy; } }

        private RegisterModel? _registerModel;
        private string? _successMessage;
        public string? SuccessMessage { get { return _successMessage; } }
        private List<string> _apiErrors = new();
        public List<string> ApiErrors { get { return _apiErrors; } }

        private ManageInfoModel? _manageInfoModel;

        public IdentityAPIService(IHttpClientFactory httpClientFactory, SessionService sessionService)
        {
            _httpClientFactory = httpClientFactory;
            _sessionService = sessionService;
        }

        public async Task HandleLoginAsync(LoginModel loginModel)
        {
            _loginModel = loginModel;
            _isBusy = true;
            _errorMessage = null;
            _successMessage = null;
            _apiErrors.Clear();

            try
            {
                using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
                var response = await httpClient.PostAsJsonAsync("login", _loginModel);


                if (response.IsSuccessStatusCode)
                {
                    var token = await response.Content.ReadFromJsonAsync<AccessTokenResponse>();

                    if (string.IsNullOrEmpty(token?.AccessToken))
                    {
                        _errorMessage = "API'et svarede, men returnerede intet access token.";
                        return;
                    }

                    _sessionService.AddUserToSession(_loginModel.Email, token.AccessToken);
                    await GetUserInfo();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _errorMessage = "Forkert e-mail eller adgangskode.";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _errorMessage = "API'et har intet /login endpoint (404).";
                }
                else
                {
                    _errorMessage = $"Login fejlede ({(int)response.StatusCode} {response.ReasonPhrase}).";
                }
            }
            catch (HttpRequestException)
            {
                _errorMessage = "Kunne ikke forbinde til API’et.";
            }
            finally
            {
                _isBusy = false;
            }
        }

        public async Task HandleRegisterAsync(RegisterModel registerModel)
        {
            _registerModel = registerModel;
            _isBusy = true;
            _successMessage = null;
            _errorMessage = null;
            _apiErrors.Clear();

            try
            {
                using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
                var response = await httpClient.PostAsJsonAsync("register", new
                {
                    _registerModel.Email,
                    _registerModel.Password
                });

                if (response.IsSuccessStatusCode)
                {
                    _successMessage = "Kontoen blev oprettet. Du kan nu logge ind.";
                    _registerModel = new();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    _errorMessage = "Kontoen kunne ikke oprettes:";
                    await ReadApiErrors(response);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _errorMessage = "API'et har intet /register endpoint (404).";
                }
                else
                {
                    _errorMessage = $"Registrering fejlede ({(int)response.StatusCode} {response.ReasonPhrase}).";
                }
            }
            catch (HttpRequestException)
            {
                _errorMessage = "Kunne ikke forbinde til API’et.";
            }
            finally
            {
                _isBusy = false;
            }
        }

        public async Task HandleManageInfoAsync(ManageInfoModel manageInfoModel)
        {
            _manageInfoModel = manageInfoModel;
            _isBusy = true;
            _successMessage = null;
            _errorMessage = null;
            _apiErrors.Clear();

            try
            {
                using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
                var response = await httpClient.PostAsJsonAsync("manage/info", new
                {
                    _manageInfoModel.Email,
                    _manageInfoModel.NewPassword,
                    _manageInfoModel.OldPassword
                });

                if (response.IsSuccessStatusCode)
                {
                    _successMessage = "Kontoen blev opdateret! Du sendes videre til login…";
                    _manageInfoModel = new();

                    await Task.Delay(1500);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    _errorMessage = "Kontoen kunne ikke opdateres:";
                    await ReadApiErrors(response);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _errorMessage = "API'et har intet /register endpoint (404).";
                }
                else
                {
                    _errorMessage = $"Opdatering fejlede ({(int)response.StatusCode} {response.ReasonPhrase}).";
                }
            }
            catch (HttpRequestException)
            {
                _errorMessage = "Kunne ikke forbinde til API’et.";
            }
            finally
            {
                _isBusy = false;
            }
        }

        private async Task ReadApiErrors(HttpResponseMessage response)
        {
            try
            {
                var problem = await response.Content.ReadFromJsonAsync<IdentityProblemResponse>();
                if (problem?.Errors is not null)
                    _apiErrors.AddRange(problem.Errors.Values.SelectMany(e => e));
            }
            catch (System.Text.Json.JsonException)
            {
                // Svaret var ikke JSON – vis blot den generelle fejlbesked.
            }
        }

        private async Task GetUserInfo()
        {
            try
            {
                using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
                var response = await httpClient.GetAsync("account/me");

                if (response.IsSuccessStatusCode)
                {
                    CurrentUserResponse? currentUserResponse = await response.Content.ReadFromJsonAsync<CurrentUserResponse>();

                    if (currentUserResponse != null)
                    {
                        _sessionService.AddUserInfoToSession(currentUserResponse.UserId, currentUserResponse.Roles);

                        return;
                    }
                    else
                    {
                        _errorMessage = "Hentningen lykkedes men det hentede objekt var tomt? ";
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    _errorMessage = "BrugerId kunne ikke hentes:";
                    await ReadApiErrors(response);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _errorMessage = "API'et har intet /register endpoint (404).";
                }
                else
                {
                    _errorMessage = $"Hentning fejlede ({(int)response.StatusCode} {response.ReasonPhrase}).";
                }
            }
            catch (HttpRequestException)
            {
                _errorMessage = "Kunne ikke forbinde til API’et.";
            }
        }
    }
}
