using System.Net.Http.Json;
using TiendaOnlineApp.Models.Pokemon;

namespace TiendaOnlineApp.Services;

public class PokemonService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://pokeapi.co/api/v2";

    public PokemonService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PokemonListResponse> GetPokemonListAsync(int offset = 0, int limit = 20)
    {
        return await _httpClient.GetFromJsonAsync<PokemonListResponse>($"{BaseUrl}/pokemon?offset={offset}&limit={limit}")
            ?? new PokemonListResponse();
    }

    public async Task<Pokemon?> GetPokemonAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Pokemon>($"{BaseUrl}/pokemon/{id}");
    }

    public async Task<Pokemon?> GetPokemonByNameAsync(string name)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<Pokemon>($"{BaseUrl}/pokemon/{name.ToLower()}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<PokemonListItem>> GetAllPokemonAsync()
    {
        var response = await GetPokemonListAsync(0, 1500);
        return response.Results;
    }

    public async Task<List<PokemonListItem>> SearchPokemonAsync(string query)
    {
        var all = await GetAllPokemonAsync();
        return all.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                  .ToList();
    }
}
