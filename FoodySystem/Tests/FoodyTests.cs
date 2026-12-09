using System.Net;
using FoodySystem.modules;
using FoodySystem.services;
using RestSharp;

namespace FoodySystem.Tests;

public class Tests
{
    private AuthServices _authServices;
    private FoodServices _foodServices;
    private readonly string? _userName = Environment.GetEnvironmentVariable("API_USERNAME");
    private readonly string? _password = Environment.GetEnvironmentVariable("API_PASSWORD");
    private readonly string? _baseUrlApi = Environment.GetEnvironmentVariable("BASEURL_API");

    [OneTimeSetUp]
    public async Task Setup()
    {
        _authServices = new AuthServices();

        if (string.IsNullOrEmpty(_userName) ||
            string.IsNullOrEmpty(_password))
        {
            throw new InvalidOperationException("Login failed: Missing credentials");
        }

        if (string.IsNullOrEmpty(_baseUrlApi))
        {
            throw new InvalidOperationException("Invalid API URL");
        }

        await _authServices.Authenticate(_baseUrlApi, _userName, _password);
        _foodServices = new FoodServices(_authServices.Client);
    }

    [Test]
    [Order(1)]
    public async Task CreateFood_Should_Return_StatusCreated()
    {
        //Arrange
        FoodDto foodDto = new FoodDto()
        {
            Name = "Duck Magré",
            Description = "Classic French dish",
            Url = ""
        };
        string foodId = "";
        try
        {
            //Act
            RestResponse<ApiResponseDto> response = await _foodServices.CreateFood(foodDto);
            //Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data?.FoodId, Is.Not.Null.And.Not.Empty);
            foodId = response.Data.FoodId;
        }
        finally
        {
            if (!string.IsNullOrEmpty(foodId))
            {
                RestResponse<ApiResponseDto> deleteResponse = await _foodServices.DeleteFoodById(foodId);

                Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            }
        }
    }

    [Test]
    [Order(2)]
    public async Task EditFood_Should_Return_StatusOk()
    {
        //Arrange
        FoodDto foodDto = new FoodDto()
        {
            Name = "Duck Magré",
            Description = "Classic French dish",
            Url = ""
        };
        RestResponse<ApiResponseDto> createdFoodResponse = await _foodServices.CreateFood(foodDto);
        Assert.That(createdFoodResponse.IsSuccessful, Is.True);
        Assert.That(createdFoodResponse.Data?.FoodId, Is.Not.Null.And.Not.Empty);
        string foodId = createdFoodResponse.Data.FoodId;
        try
        {
            //Act
            string updatedName = "Duck Magré l'Orange";
            RestResponse<ApiResponseDto> response = await _foodServices.EditNameOfFood(foodId, updatedName);

            //Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
        }
        finally
        {
            if (!string.IsNullOrEmpty(foodId))
            {
                RestResponse<ApiResponseDto> deleteResponse = await _foodServices.DeleteFoodById(foodId);

                Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            }
        }
    }

    [Test]
    [Order(3)]
    public async Task GetAllFoods_Should_Return_StatusOk()
    {
        //Arrange
        FoodDto foodDto = new FoodDto()
        {
            Name = "Pizza",
            Description = "Neapolitan",
            Url = ""
        };
        string foodId = "";
        RestResponse<ApiResponseDto> createdFoodResponse = await _foodServices.CreateFood(foodDto);
        Assert.That(createdFoodResponse.IsSuccessful, Is.True);
        Assert.That(createdFoodResponse.Data?.FoodId, Is.Not.Null.And.Not.Empty);
        foodId = createdFoodResponse.Data.FoodId;
        try
        {
            //Act 
            RestResponse<FoodDto[]> response = await _foodServices.GetAllFoods();
            //Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Length.GreaterThan(0));
            Assert.That(response.Data.Any(food => food.Name == foodDto.Name), Is.True);
        }
        finally
        {
            if (!string.IsNullOrEmpty(foodId))
            {
                RestResponse<ApiResponseDto> deleteResponse = await _foodServices.DeleteFoodById(foodId);

                Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            }
        }
    }

    [Test]
    [Order(4)]
    public async Task DeleteFoodById_Should_Return_StatusOk()
    {
        //Arrange
        FoodDto foodDto = new FoodDto
        {
            Name = "Duck Magré",
            Description = "Classic French dish",
            Url = ""
        };
        RestResponse<ApiResponseDto> createdFoodResponse = await _foodServices.CreateFood(foodDto);
        Assert.That(createdFoodResponse.IsSuccessful, Is.True);
        Assert.That(createdFoodResponse.Data?.FoodId, Is.Not.Null.And.Not.Empty);
        string foodId = createdFoodResponse.Data.FoodId;

        //Act
        RestResponse<ApiResponseDto> response = await _foodServices.DeleteFoodById(foodId);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
    }

    [Test]
    [Order(5)]
    public async Task CreateFood_Should_Return_StatusBadRequest()
    {
        //Arrange
        FoodDto foodDto = new FoodDto();
        //Act
        RestResponse<ApiResponseDto> response = await _foodServices.CreateFood(foodDto);
        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    [Order(6)]
    public async Task EditFood_Should_Return_StatusNotFound()
    {
        //Arrange
        string foodId = "none";
        string name = "duck magre";

        //Act 
        RestResponse<ApiResponseDto> response = await _foodServices.EditNameOfFood(foodId, name);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(response.Data?.Msg, Is.EqualTo("No food revues..."));
    }

    [Test]
    [Order(7)]
    public async Task DeleteFood_Should_Return_StatusNotFound()
    {
        //Arrange
        string foodId = "none";

        //Act 
        RestResponse<ApiResponseDto> response = await _foodServices.DeleteFoodById(foodId);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(response.Data?.Msg, Is.EqualTo("Unable to delete this food revue!"));
    }
}