using FoodySystem.modules;
using RestSharp;

namespace FoodySystem.services;

public class FoodServices
{
    private readonly RestClient _restClient;

    public FoodServices(RestClient restClient)
    {
        _restClient = restClient;
    }

    public async Task<RestResponse<ApiResponseDto>> CreateFood(FoodDto food)
    {
        RestRequest request = new RestRequest("/api/Food/Create", Method.Post);
        request.AddJsonBody(food);
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }
    

    public async Task<RestResponse<ApiResponseDto>> EditNameOfFood(string foodId,string foodName)
    {
        RestRequest request = new RestRequest($"/api/Food/Edit/{foodId}", Method.Patch);

        request.AddJsonBody(new[]
        {
            new
            {
                operationType = 0,
                path = "/name",
                op = "replace",
                from = (string?)null,
                value = foodName
            }
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<FoodDto[]>> GetAllFoods()
    {
        RestRequest request = new RestRequest("/api/Food/All");

        return await _restClient.ExecuteAsync<FoodDto[]>(request);
    }

    public async Task<RestResponse<ApiResponseDto>> DeleteFoodById(string foodId)
    {
        
        RestRequest request = new RestRequest($"/api/Food/Delete/{foodId}", Method.Delete);
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }
    
}