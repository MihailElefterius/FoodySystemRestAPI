using System.Net;
using FoodySystem.modules;
using FoodySystem.services;
using RestSharp;

namespace FoodySystem.Tests;

public class Tests
{
    private ApiClient _apiClient;
    private string? _userName = Environment.GetEnvironmentVariable("API_USERNAME");
    private readonly string? _password = Environment.GetEnvironmentVariable("API_PASSWORD");
    private string? _baseUrlApi = "http://144.91.123.158:81/";

    [OneTimeSetUp]
    public async Task Setup()
    {
        _apiClient = new ApiClient();

        if (string.IsNullOrEmpty(_userName) ||
            string.IsNullOrEmpty(_password) ||
            string.IsNullOrEmpty(_baseUrlApi))
        {
            throw new InvalidOperationException("Login failed: Missing credentials");
        }

        await _apiClient.Authenticate(_baseUrlApi, _userName, _password);
    }

    [Test]
    [Order(1)]
    public async Task CreateFood_Should_Return_StatusCreated()
    {
        //Act && Assert

        RestResponse<ApiResponseDto> response = await _apiClient.CreateFood();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(response.Data?.FoodId, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Order(2)]
    public async Task EditFood_Should_Return_StatusOk()
    {
        //Act && Assert
        RestResponse<ApiResponseDto> response = await _apiClient.EditNameOfFood();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
    }

    [Test]
    [Order(3)]
    public async Task GetAllFoods_Should_Return_StatusOk()
    {
        //Act && Assert
        RestResponse<FoodDto[]> response = await _apiClient.GetAllFoods();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Data, Is.Not.Null.And.Length.GreaterThan(0));
    }
    [Test]
    [Order(4)]
    public async Task DeleteFoodById_Should_Return_StatusOk()
    {
        //Act && Assert
        RestResponse<ApiResponseDto> response = await _apiClient.DeleteFoodById();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Data?.Msg,Is.EqualTo("Deleted successfully!"));
    }
    [Test]
    [Order(5)]
    public async Task CreateFood_Should_Return_StatusBadRequest()
    {
        //Act && Assert

        RestResponse<ApiResponseDto> response = await _apiClient.CreateFoodWithNoFields();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
    [Test]
    [Order(6)]
    public async Task EditFood_Should_Return_StatusNotFound()
    {
        //Act && Assert

        RestResponse<ApiResponseDto> response = await _apiClient.EditNameOfFoodThatDoesNotExist();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(response.Data?.Msg,Is.EqualTo("No food revues..."));
        
    }
    [Test]
    [Order(7)]
    public async Task DeleteFood_Should_Return_StatusNotFound()
    {
        //Act && Assert

        RestResponse<ApiResponseDto> response = await _apiClient.DeleteFoodByIdThatDoesNotExist();
      
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(response.Data?.Msg,Is.EqualTo("Unable to delete this food revue!"));
    }
}