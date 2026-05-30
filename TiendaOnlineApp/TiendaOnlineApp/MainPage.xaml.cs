namespace TiendaOnlineApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnTiendaTapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("//TiendaMainPage");
        }

        private async void OnRickAndMortyTapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("//CharacterListPage");
        }

        private async void OnPokemonTapped(object? sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("//PokemonListPage");
        }
    }
}
