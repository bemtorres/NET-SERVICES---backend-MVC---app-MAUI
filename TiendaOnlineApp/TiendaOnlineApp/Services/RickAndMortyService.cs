using System.Net.Http.Json;
using TiendaOnlineApp.Models.RickAndMorty;

namespace TiendaOnlineApp.Services;

public class RickAndMortyService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://rickandmortyapi.com/api";

    public RickAndMortyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse<Character>> GetCharactersAsync(int page = 1)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<Character>>($"{BaseUrl}/character?page={page}")
            ?? new ApiResponse<Character>();
    }

    public async Task<List<Character>> GetAllCharactersAsync()
    {
        var response = await GetCharactersAsync(1);
        return response.Results;
    }

    public async Task<List<Character>> GetNextPageAsync(int page)
    {
        var response = await GetCharactersAsync(page);
        return response.Results;
    }

    public async Task<Character?> GetCharacterAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Character>($"{BaseUrl}/character/{id}");
    }

    public async Task<ApiResponse<Episode>> GetEpisodesAsync(int page = 1)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<Episode>>($"{BaseUrl}/episode?page={page}")
            ?? new ApiResponse<Episode>();
    }

    public async Task<Episode?> GetEpisodeAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Episode>($"{BaseUrl}/episode/{id}");
    }

    public async Task<List<Character>> SearchCharactersAsync(string name)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<Character>>($"{BaseUrl}/character/?name={name}");
            return response?.Results ?? new List<Character>();
        }
        catch
        {
            return new List<Character>();
        }
    }
}
