
using RestSharp;
using StorySpoil.Models;

namespace StorySpoil.Services;

public class StorySpoilRestServices
{
    private readonly RestClient _restClient;

    public StorySpoilRestServices(RestClient restClient)
    {
        _restClient = restClient;
    }

    public async Task<RestResponse<ApiResponseDto>> CreateNewSpoiler(StoryDto storyDto)
    {
        RestRequest request = new RestRequest("/api/Story/Create", Method.Post);
        request.AddJsonBody(storyDto);
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<ApiResponseDto>> EditStorySpoiler(string? storyId, string? title, string? description)
    {
        RestRequest request = new RestRequest($"/api/Story/Edit/{storyId}", Method.Put);
        request.AddJsonBody(new
        {
            title,
            description,
            url = ""
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<StoryDto[]>> GetAllStories()
    {
        RestRequest request = new RestRequest("/api/Story/All");
        return await _restClient.ExecuteAsync<StoryDto[]>(request);
    }

    public async Task<RestResponse<ApiResponseDto>> DeleteStorySpoiler(string storyId)
    {
        RestRequest request = new RestRequest($"/api/Story/Delete/{storyId}", Method.Delete);
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
        
    }
}