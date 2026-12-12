using System.Net;
using RestSharp;
using StorySpoil.Models;
using StorySpoil.Services;

namespace StorySpoil.Tests;

public class StorySpoilTests
{
    private AuthServices _authServices;
    private StorySpoilRestServices _storySpoilRestServices;
    private static string? _storyId;
    private readonly string? _username = Environment.GetEnvironmentVariable("API_USERNAME");
    private readonly string? _password =Environment.GetEnvironmentVariable("API_PASSWORD");
    private readonly string? _baseUrl = Environment.GetEnvironmentVariable("API_BASEURL");

    [OneTimeSetUp]
    public async Task SetUp()
    {
        _authServices = new AuthServices();
        if (string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_password))
        {
            throw new InvalidOperationException("Login failed: Invalid credentials!");
        }

        if (string.IsNullOrEmpty(_baseUrl))
        {
            throw new InvalidOperationException("Invalid API URL!");
        }

        await _authServices.Authenticate(_baseUrl, _username, _password);
        _storySpoilRestServices = new StorySpoilRestServices(_authServices.Client);
    }

    [Test]
    [Order(1)]
    public async Task CreateStorySpoilShouldReturnStatusCreated()
    {
        //Arrange
        StoryDto storyDto = new StoryDto
        {
            Title = "Heavy Spoiler",
            Description =
                "There was little left what he could do to help her now, she was exposed and known to be involved in the scheme.",
            Url = ""
        };
        //Act
        RestResponse<ApiResponseDto> response = await _storySpoilRestServices.CreateNewSpoiler(storyDto);
        //Assert
        _storyId = response.Data?.StoryId;
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(response.Data?.StoryId, Is.Not.Null.And.Not.Empty);
        Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));
    }

    [Test]
    [Order(2)]
    public async Task EditStorySpoilShouldReturnStatusOk()
    {
        //Arrange
        StoryDto storyDto = new StoryDto
        {
            Title = "Heavy Spoiler!",
            Description =
                "There was little left what he could do to help her now, she was exposed and known to be involved in the scheme. " +
                "She knew she couldnt get away with it but her feelings had gotten the best of her already.",
            Url = ""
        };
        //Act
        RestResponse<ApiResponseDto> response =
            await _storySpoilRestServices.EditStorySpoiler(_storyId, storyDto.Title, storyDto.Description);
        //Assert

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
    }

    [Test]
    [Order(3)]
    public async Task GetAllSpoilersShouldReturnOk()
    {
        //Act && Assert
        RestResponse<StoryDto[]> response = await _storySpoilRestServices.GetAllStories();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Content?.Length, Is.GreaterThan(0));
        Assert.That(response.Data?.Any(story => story.Title == "Heavy Spoiler!"), Is.True);
    }

    [Test]
    [Order(4)]
    public async Task DeleteStorySpoilShouldReturnStatusOk()
    {
        //Act && Assert
        if (_storyId != null)
        {
            RestResponse<ApiResponseDto> response =
                await _storySpoilRestServices.DeleteStorySpoiler(_storyId);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
            _storyId = null;
        }
    }

    [Test]
    [Order(5)]
    public async Task CreateStorySpoilShouldReturnStatusBadRequest()
    {
        //Arrange
        StoryDto storyDto = new StoryDto
        {
            Title = "",
            Description =
                "",
            Url = ""
        };
        //Act
        RestResponse<ApiResponseDto> response = await _storySpoilRestServices.CreateNewSpoiler(storyDto);
        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    [Order(6)]
    public async Task EditStorySpoilShouldReturnStatusNotFound()
    {
        //Arrange
        StoryDto storyDto = new StoryDto
        {
            Title = "Heavy Spoiler!",
            Description =
                "There was little left what he could do to help her now, she was exposed and known to be involved in the scheme. " +
                "She knew she couldnt get away with it but her feelings had gotten the best of her already.",
            Url = ""
        };
        _storyId = "none";
        //Act

        RestResponse<ApiResponseDto> response =
            await _storySpoilRestServices.EditStorySpoiler(_storyId, storyDto.Title, storyDto.Description);
        //Assert

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(response.Data?.Msg, Is.EqualTo("No spoilers..."));
    }

    [Test]
    [Order(7)]
    public async Task DeleteStorySpoilShouldReturnStatusBadRequest()
    {
        //Arrange
        _storyId = "none";
        //Act

        RestResponse<ApiResponseDto> response =
            await _storySpoilRestServices.DeleteStorySpoiler(_storyId);
        //Assert

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(response.Data?.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
    }
}