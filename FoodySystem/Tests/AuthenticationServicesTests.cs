using System.Net;
using FoodySystem.modules;
using FoodySystem.services;
using RestSharp;

namespace FoodySystem.Tests;

public class AuthenticationServicesTests
{
    private AuthServices _authServices;
    private readonly string _userName = Environment.GetEnvironmentVariable("API_USERNAME")!;
    private readonly string _password = Environment.GetEnvironmentVariable("API_PASSWORD")!;
    private readonly string _baseUrlApi = Environment.GetEnvironmentVariable("BASEURL_API")!;

    [SetUp]
    public void SetUp()
    {
        _authServices = new AuthServices();
    }

    [Test]
    public async Task Authenticate_Should_Return_Status_Ok()
    {
        //Arrange
        await _authServices.Authenticate(_baseUrlApi, _userName, _password);
        RestClient restClient = _authServices.Client;
        //Act
        RestRequest request = new RestRequest("/api/Food/All");

        RestResponse<FoodDto[]> response = await restClient.ExecuteAsync<FoodDto[]>(request);
        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.IsSuccessful, Is.True);
        Assert.That(response.Data, Is.Not.Null);
    }

    [Test]
    public async Task Should_Return_Status_UnAuthorized()
    {
        //Arrange
        RestClient restClient = _authServices.CreateUnAuthenticatedClient(_baseUrlApi);

        //Act
        RestRequest request = new RestRequest("/api/Food/All");

        RestResponse<FoodDto[]> response = await restClient.ExecuteAsync<FoodDto[]>(request);
        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(response.IsSuccessful, Is.False);
    }

    [Test]
    public void Should_Throw_An_Exception_When_Response_Is_Not_Successful()
    {
        //Act && Assert
        InvalidOperationException invalidOperationException =
            Assert.ThrowsAsync<InvalidOperationException>(async () => await
                _authServices.Authenticate(_baseUrlApi, _userName, "password"));
        Assert.That(invalidOperationException.Message,Does.StartWith("Authentication failed:"));
    }
}