using Microsoft.Extensions.Logging;
using TiendaOnlineApp.Services;
using TiendaOnlineApp.Views.RickAndMorty;
using TiendaOnlineApp.Views.Pokemon;
using TiendaOnlineApp.Views.TiendaOnline;

namespace TiendaOnlineApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddHttpClient<RickAndMortyService>(client =>
            {
                client.BaseAddress = new Uri("https://rickandmortyapi.com/api");
            });

            builder.Services.AddHttpClient<PokemonService>(client =>
            {
                client.BaseAddress = new Uri("https://pokeapi.co/api/v2");
            });

            builder.Services.AddHttpClient<TiendaService>(client =>
            {
#if WINDOWS
                client.BaseAddress = new Uri("http://localhost:5150");
#elif ANDROID
                client.BaseAddress = new Uri("http://10.0.2.2:5150");
#else
                client.BaseAddress = new Uri("http://192.168.1.89:5150");
#endif
                client.Timeout = TimeSpan.FromSeconds(5);
            });

            builder.Services.AddTransient<CharacterListPage>();
            builder.Services.AddTransient<CharacterDetailPage>();
            builder.Services.AddTransient<PokemonListPage>();
            builder.Services.AddTransient<PokemonDetailPage>();
            builder.Services.AddTransient<TiendaMainPage>();
            builder.Services.AddTransient<ProductosPage>();
            builder.Services.AddTransient<PedidosPage>();
            builder.Services.AddTransient<NoServerModal>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
