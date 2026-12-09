using FoodySystem.modules;
using RestSharp;
using RestSharp.Authenticators;

namespace FoodySystem.services;

public class AuthServices
{
    public RestClient Client { get; private set; } = new();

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
}