using RestSharp;
using RestSharp.Authenticators;
using StorySpoil.Models;

namespace StorySpoil.Services;

public class AuthServices
{
    private RestClient _restClient = new();

    public RestClient Client
    {
        get => _restClient;
        private set => _restClient = value;
    }

    public async Task Authenticate(string baseUrl, string userName, string password)
    {
        _restClient = new RestClient(baseUrl);

        RestRequest request = new RestRequest("/api/User/Authentication", Method.Post);
        request.AddJsonBody(new
        {
            userName,
            password
        });

        RestResponse<AuthDto> response = await _restClient.ExecuteAsync<AuthDto>(request);
        if (!response.IsSuccessful)
        {
            throw new InvalidOperationException($"Authentication failed: {response.StatusCode} - {response.Content}");
        }

        if (response.Data != null)
        {
            string token = response.Data.AccessToken;
            
            RestClientOptions restClientOptions = new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            _restClient = new RestClient(restClientOptions);
        }
    }

    public RestClient Unauthenticated(string baseUrl)
    {
        return new RestClient(baseUrl);
    }
}