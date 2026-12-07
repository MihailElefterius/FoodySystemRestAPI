using FoodySystem.modules;
using RestSharp;
using RestSharp.Authenticators;

namespace FoodySystem.services;

public class ApiClient
{
    private RestClient? _restClient;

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
        
        if (!response.IsSuccessful || response.Data?.AccessToken == null)
        {
            throw new InvalidOperationException($"Authentication failed: {response.StatusCode} - {response.Content}");
        }

        string token = response.Data.AccessToken;

        RestClientOptions options = new RestClientOptions(baseUrl)
        {
            Authenticator = new JwtAuthenticator(token)
        };

        _restClient = new RestClient(options);
    }

    public async Task<RestResponse<ApiResponseDto>> CreateFood()
    {
        RestRequest request = new RestRequest("/api/Food/Create", Method.Post);
        request.AddJsonBody(new
        {
            name = "Pizza",
            description = "Neapolitan Italian",
            url = ""
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<string> LastFoodId()
    {
        RestResponse<ApiResponseDto> response = await CreateFood();

        if (response.Data?.FoodId == null)
        {
            throw new InvalidOperationException("Food ID was not returned.");
        }

        return response.Data.FoodId;
    }

    public async Task<RestResponse<ApiResponseDto>> EditNameOfFood()
    {
        string foodId = await LastFoodId();

        RestRequest request = new RestRequest($"/api/Food/Edit/{foodId}", Method.Patch);

        request.AddJsonBody(new[]
        {
            new
            {
                operationType = 0,
                path = "/name",
                op = "replace",
                from = (string?)null,
                value = "Updated Pizza Name"
            }
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<FoodDto[]>> GetAllFoods()
    {
        RestRequest request = new RestRequest("/api/Food/All");

        return await _restClient.ExecuteAsync<FoodDto[]>(request);
    }

    public async Task<RestResponse<ApiResponseDto>> DeleteFoodById()
    {
        string foodId = await LastFoodId();
        RestRequest request = new RestRequest($"/api/Food/Delete/{foodId}", Method.Delete);
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<ApiResponseDto>> CreateFoodWithNoFields()
    {
        RestRequest request = new RestRequest("/api/Food/Create", Method.Post);
        request.AddJsonBody(new
        {
            name = "",
            description = "",
            url = ""
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<ApiResponseDto>> EditNameOfFoodThatDoesNotExist()
    {
        string foodId = "non-existent";

        RestRequest request = new RestRequest($"/api/Food/Edit/{foodId}", Method.Patch);

        request.AddJsonBody(new[]
        {
            new
            {
                operationType = 0,
                path = "/name",
                op = "replace",
                from = (string?)null,
                value = "Updated Pizza Name"
            }
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<ApiResponseDto>> DeleteFoodByIdThatDoesNotExist()
    {
        string foodId = "non-existent";
        RestRequest request = new RestRequest($"/api/Food/Delete/{foodId}", Method.Delete);
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }
}