using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TiendaOnlineApp.Models.RickAndMorty;
using TiendaOnlineApp.Services;

namespace TiendaOnlineApp.ViewModels.RickAndMorty;

public class CharacterListViewModel : INotifyPropertyChanged
{
    private readonly RickAndMortyService _service;
    private List<Character> _allCharacters = new();
    private string _searchText = string.Empty;
    private bool _isLoading;
    private int _currentPage = 1;
    private bool _hasMorePages = true;

    public CharacterListViewModel(RickAndMortyService service)
    {
        _service = service;
        Characters = new ObservableCollection<Character>();
        SearchCommand = new Command(OnSearch);
    }

    public ObservableCollection<Character> Characters { get; }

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

    public async Task LoadCharactersAsync()
    {
        if (Characters.Count > 0) return;

        IsLoading = true;
        _currentPage = 1;
        _hasMorePages = true;

        try
        {
            _allCharacters = await _service.GetAllCharactersAsync();
            RefreshList();
        }
        catch (Exception ex)
        {
            if (Shell.Current?.CurrentPage != null)
            {
                await Shell.Current.CurrentPage.DisplayAlertAsync("Error", $"Failed to load characters: {ex.Message}", "OK");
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
            var newCharacters = await _service.GetNextPageAsync(_currentPage);

            if (newCharacters.Count == 0)
            {
                _hasMorePages = false;
            }
            else
            {
                foreach (var character in newCharacters)
                {
                    _allCharacters.Add(character);
                    Characters.Add(character);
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
        Characters.Clear();

        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? _allCharacters
            : _allCharacters
                .Where(c => c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                           c.Species.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                .ToList();

        foreach (var character in filtered)
        {
            Characters.Add(character);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
