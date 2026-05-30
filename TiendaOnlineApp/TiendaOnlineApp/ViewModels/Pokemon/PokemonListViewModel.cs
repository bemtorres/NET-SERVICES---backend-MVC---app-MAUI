using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TiendaOnlineApp.Models.Pokemon;
using TiendaOnlineApp.Services;

namespace TiendaOnlineApp.ViewModels.Pokemon;

public class PokemonListViewModel : INotifyPropertyChanged
{
    private readonly PokemonService _service;
    private List<PokemonListItem> _allPokemon = new();
    private string _searchText = string.Empty;
    private bool _isLoading;
    private int _currentPage = 0;
    private const int PageSize = 20;
    private bool _hasMorePages = true;

    public PokemonListViewModel(PokemonService service)
    {
        _service = service;
        Pokemon = new ObservableCollection<PokemonListItem>();
        SearchCommand = new Command(OnSearch);
    }

    public ObservableCollection<PokemonListItem> Pokemon { get; }

    public ICommand SearchCommand { get; }

    public string SearchText
    {
        get => _searchText;
        set { _searchText = value; OnPropertyChanged(); }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public async Task LoadPokemonAsync()
    {
        if (Pokemon.Count > 0) return;

        IsLoading = true;
        _currentPage = 0;
        _hasMorePages = true;

        try
        {
            var response = await _service.GetPokemonListAsync(0, PageSize);
            _allPokemon = response.Results;
            _hasMorePages = response.Next != null;
            RefreshList();
        }
        catch (Exception ex)
        {
            if (Shell.Current?.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlertAsync("Error", $"Failed to load Pokemon: {ex.Message}", "OK");
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task LoadMoreAsync()
    {
        if (IsLoading || !_hasMorePages || !string.IsNullOrWhiteSpace(SearchText)) return;

        IsLoading = true;

        try
        {
            _currentPage++;
            var response = await _service.GetPokemonListAsync(_currentPage * PageSize, PageSize);

            if (response.Results.Count == 0)
            {
                _hasMorePages = false;
            }
            else
            {
                _hasMorePages = response.Next != null;
                foreach (var pokemon in response.Results)
                {
                    _allPokemon.Add(pokemon);
                    Pokemon.Add(pokemon);
                }
            }
        }
        catch
        {
            _hasMorePages = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void OnSearch()
    {
        RefreshList();
    }

    private void RefreshList()
    {
        Pokemon.Clear();

        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allPokemon
            : _allPokemon
                .Where(p => p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                .ToList();

        foreach (var pokemon in filtered)
        {
            Pokemon.Add(pokemon);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
