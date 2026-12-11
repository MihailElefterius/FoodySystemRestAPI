using FoodySystem.modules;
using RestSharp;
using RestSharp.Authenticators;

namespace FoodySystem.services;

public class AuthServices
{
    private  RestClient _restClient = new();

    public RestClient Client
    {
        get => _restClient;
        private set => _restClient = value;
    }

    public async Task Authenticate(string baseUrl, string userName, string password)
    {
        Client = new RestClient(baseUrl);

        RestRequest request = new RestRequest("/api/User/Authentication", Method.Post);
        request.AddJsonBody(new
        {
            userName,
            password
        });

        RestResponse<AuthDto> response = await Client.ExecuteAsync<AuthDto>(request);

        if (!response.IsSuccessful || response.Data?.AccessToken == null)
        {
            throw new InvalidOperationException($"Authentication failed: {response.StatusCode} - {response.Content}");
        }

        string token = response.Data.AccessToken;

        RestClientOptions options = new RestClientOptions(baseUrl)
        {
            Authenticator = new JwtAuthenticator(token)
        };

        Client = new RestClient(options);
    }

    public RestClient CreateUnAuthenticatedClient(string baseUrl)
    {
        return new RestClient(baseUrl);
    }
}