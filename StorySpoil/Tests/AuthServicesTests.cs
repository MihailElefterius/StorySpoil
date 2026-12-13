using System.Net;
using RestSharp;
using StorySpoil.Models;
using StorySpoil.Services;

namespace StorySpoil.Tests;

public class AuthServicesTests
{
    private AuthServices _authServices;
    private readonly string _username = Environment.GetEnvironmentVariable("API_USERNAME")!;
    private readonly string _password = Environment.GetEnvironmentVariable("API_PASSWORD")!;
    private readonly string _baseUrl = Environment.GetEnvironmentVariable("API_BASEURL")!;
    
    [SetUp]
    public void SetUp()
    {
        _authServices = new AuthServices();
        
    }

    [Test]
    public async Task Authenticate_Should_Return_StatusOk()
    {
        //Arrange
        await _authServices.Authenticate(_baseUrl, _username, _password);
        RestClient restClient = _authServices.Client;
        //Act
        RestRequest request = new RestRequest("/api/Story/All");
        RestResponse<StoryDto[]> response = await restClient.ExecuteAsync<StoryDto[]>(request);
        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }
    
    [Test]
    public async Task Client_Should_ThrowAnException_With_NonSuccessful_Response()
    {
        //Act && Assert
        InvalidOperationException invalidOperationException =
            Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _authServices.Authenticate(_baseUrl, "noName", "noPass"));
        Assert.That(invalidOperationException, Is.Not.Null);
        Assert.That(invalidOperationException.Message,
            Does.StartWith("Authentication failed:"));
    }

    [Test]
    public async Task UnauthenticatedClient_Should_Return_Status_Unauthorized()
    {
        //Arrange
        RestClient client = _authServices.Unauthenticated(_baseUrl);
        //Act
        RestRequest request = new RestRequest("/api/Story/Create",Method.Post);
        RestResponse<ApiResponseDto> response = await client.ExecuteAsync<ApiResponseDto>(request);
        //Assert
        
        Assert.That(response.StatusCode,Is.EqualTo(HttpStatusCode.Unauthorized));
    }
}