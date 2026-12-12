using System.Net;
using RestSharp;
using StorySpoil.Models;
using StorySpoil.Services;

namespace StorySpoil.Tests;

public class StorySpoilTests
{
    private AuthServices _authServices;
    private StorySpoilRestServices _storySpoilRestServices;
    private readonly string? _username = Environment.GetEnvironmentVariable("API_USERNAME");
    private readonly string? _password = Environment.GetEnvironmentVariable("API_PASSWORD");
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
    public async Task CreateStorySpoilShouldReturnStatusCreated()
    {
        //Arrange
        StoryDto storyDto = CreateTestStory();
        string? storyId = null;
        //Act
        try
        {
            RestResponse<ApiResponseDto> response = await _storySpoilRestServices.CreateNewSpoiler(storyDto);
            storyId = response.Data?.StoryId;

            //Assert

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data?.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));
        }
        finally
        {
            if (!string.IsNullOrEmpty(storyId))
            {
                RestResponse response = await Clean(storyId);
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            }
        }
    }

    [Test]
    public async Task EditStorySpoilShouldReturnStatusOk()
    {
        //Arrange
        string? storyId = null;
        StoryDto storyDto = CreateTestStory();
        try
        {
            RestResponse<ApiResponseDto> responseForStorySpoiler =
                await _storySpoilRestServices.CreateNewSpoiler(storyDto);
            storyId = responseForStorySpoiler.Data?.StoryId;
            Assert.That(responseForStorySpoiler.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            Assert.That(storyId, Is.Not.Null.And.Not.Empty);
            StoryDto storyDtoToEdit = new()
            {
                Title = "Updated Heavy Spoiler!",
                Description = "Updated description for the story.",
                Url = ""
            };

            // Act
            RestResponse<ApiResponseDto> editedResponse =
                await _storySpoilRestServices.EditStorySpoiler(
                    storyId, storyDtoToEdit.Title, storyDtoToEdit.Description);

            RestResponse<StoryDto[]> responseAfterEdit =
                await _storySpoilRestServices.GetAllStories();

            Assert.That(responseAfterEdit.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseAfterEdit.Data, Is.Not.Null.And.Not.Empty);

            StoryDto? editedStory = responseAfterEdit.Data?
                .FirstOrDefault(story => story.Title == storyDtoToEdit.Title);

            // Assert
            Assert.That(editedResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(editedResponse.Data?.Msg, Is.EqualTo("Successfully edited"));
            Assert.That(editedStory?.Title, Is.EqualTo(storyDtoToEdit.Title));
            Assert.That(editedStory?.Description, Is.EqualTo(storyDtoToEdit.Description));
        }
        finally
        {
            if (!string.IsNullOrEmpty(storyId))
            {
                RestResponse response = await Clean(storyId);
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            }
        }
    }

    [Test]
    public async Task GetAllSpoilersShouldReturnOk()
    {
        //Arrange
        string? storyId = null;
        StoryDto storyDto = CreateTestStory();
        try
        {
            RestResponse<ApiResponseDto> responseForStorySpoiler =
                await _storySpoilRestServices.CreateNewSpoiler(storyDto);
            storyId = responseForStorySpoiler.Data?.StoryId;
            Assert.That(responseForStorySpoiler.StatusCode,
                Is.EqualTo(HttpStatusCode.Created));

            Assert.That(storyId, Is.Not.Null.And.Not.Empty);
            //Act
            RestResponse<StoryDto[]> response = await _storySpoilRestServices.GetAllStories();
            //Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);

            Assert.That(response.Data?.Any(story => story.Title == "Heavy Spoiler!"), Is.True);
        }
        finally
        {
            if (!string.IsNullOrEmpty(storyId))
            {
                RestResponse response = await Clean(storyId);
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            }
        }
    }

    [Test]
    public async Task DeleteStorySpoilShouldReturnStatusOk()
    {
        // Arrange
        StoryDto storyDto = CreateTestStory();

        string? storyId = null;
        bool isDeleted = false;

        try
        {
            RestResponse<ApiResponseDto> responseForStorySpoiler =
                await _storySpoilRestServices.CreateNewSpoiler(storyDto);

            storyId = responseForStorySpoiler.Data?.StoryId;

            Assert.That(storyId, Is.Not.Null.And.Not.Empty);

            // Act
            RestResponse<ApiResponseDto> response =
                await _storySpoilRestServices.DeleteStorySpoiler(storyId);

            isDeleted = response.StatusCode == HttpStatusCode.OK;

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
        }
        finally
        {
            if (!string.IsNullOrEmpty(storyId) && !isDeleted)
            {
                await Clean(storyId);
            }
        }
    }

    [Test]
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
    public async Task CreateStorySpoilShouldReturnStatusUnauthorized()
    {
        //Arrange

        if (_baseUrl != null)
        {
            StorySpoilRestServices storySpoilRestServices =
                new StorySpoilRestServices(_authServices.Unauthenticated(_baseUrl));
            StoryDto storyDto = CreateTestStory();
            //Act
            RestResponse<ApiResponseDto> response = await storySpoilRestServices.CreateNewSpoiler(storyDto);
            //Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }
    }

    [Test]
    public async Task EditStorySpoilShouldReturnStatusNotFound()
    {
        //Arrange
        StoryDto dto = CreateTestStory();
        string storyId = "none";
        //Act

        RestResponse<ApiResponseDto> response =
            await _storySpoilRestServices.EditStorySpoiler(storyId, dto.Title, dto.Description);
        //Assert

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(response.Data?.Msg, Is.EqualTo("No spoilers..."));
    }

    [Test]
    public async Task EditStorySpoilShouldReturnStatusUnauthorized()
    {
        //Arrange
        string? storyId = null;
        StoryDto storyDto = CreateTestStory();
        try
        {
            RestResponse<ApiResponseDto> responseForStorySpoiler =
                await _storySpoilRestServices.CreateNewSpoiler(storyDto);

            storyId = responseForStorySpoiler.Data?.StoryId;

            Assert.That(storyId, Is.Not.Null.And.Not.Empty);

            if (_baseUrl != null)
            {
                StorySpoilRestServices storySpoilRestServices =
                    new StorySpoilRestServices(_authServices.Unauthenticated(_baseUrl));

                //Act
                RestResponse<ApiResponseDto> response =
                    await storySpoilRestServices.EditStorySpoiler(storyId, storyDto.Title, storyDto.Description);
                //Assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            }
        }
        finally
        {
            if (!string.IsNullOrEmpty(storyId))
            {
                await Clean(storyId);
            }
        }
    }

    [Test]
    public async Task GetAllSpoilersShouldReturnStatusUnauthorized()
    {
        // Arrange
        if (_baseUrl != null)
        {
            StorySpoilRestServices storySpoilRestServices =
                new StorySpoilRestServices(_authServices.Unauthenticated(_baseUrl));

            // Act
            RestResponse<StoryDto[]> response =
                await storySpoilRestServices.GetAllStories();

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }
    }

    [Test]
    public async Task DeleteStorySpoilShouldReturnStatusBadRequest()
    {
        //Arrange
        string storyId = "none";
        //Act

        RestResponse<ApiResponseDto> response =
            await _storySpoilRestServices.DeleteStorySpoiler(storyId);
        //Assert

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(response.Data?.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
    }

    [Test]
    public async Task DeleteStorySpoilShouldReturnStatusUnauthorized()
    {
        //Arrange
        string? storyId = null;
        StoryDto storyDto = CreateTestStory();
        try
        {
            RestResponse<ApiResponseDto> responseForStorySpoiler =
                await _storySpoilRestServices.CreateNewSpoiler(storyDto);

            storyId = responseForStorySpoiler.Data?.StoryId;

            Assert.That(storyId, Is.Not.Null.And.Not.Empty);

            if (_baseUrl != null)
            {
                StorySpoilRestServices storySpoilRestServices =
                    new StorySpoilRestServices(_authServices.Unauthenticated(_baseUrl));

                //Act
                RestResponse<ApiResponseDto> response =
                    await storySpoilRestServices.DeleteStorySpoiler(storyId);
                //Assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            }
        }
        finally
        {
            if (!string.IsNullOrEmpty(storyId))
            {
                await Clean(storyId);
            }
        }
    }

    private Task<RestResponse<ApiResponseDto>> Clean(string id)
    {
        return _storySpoilRestServices.DeleteStorySpoiler(id);
    }

    private StoryDto CreateTestStory()
    {
        return new StoryDto
        {
            Title = "Heavy Spoiler!",
            Description =
                "There was little left what he could do to help her now, she was exposed and known to be involved in the scheme. " +
                "She knew she couldn't get away with it but her feelings had gotten the best of her already.",
            Url = ""
        };
    }
}