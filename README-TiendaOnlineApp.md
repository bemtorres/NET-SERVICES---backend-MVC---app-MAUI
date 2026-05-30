# TiendaOnlineApp - Frontend Mobile

Aplicacion mobile multiplataforma construida con .NET MAUI 10.0.

## Descripcion

App mobile que integra 4 modulos: un conector con la API de la tienda online local, y 3 mini-proyectos (Tienda, Rick & Morty, Pokedex) con interfaz de colores pasteles y modo light forzado.

## Tecnologias

- .NET MAUI 10.0
- C# 13
- XAML
- Arquitectura MVVM
- HttpClient para consumo de APIs

## Plataformas Soportadas

| Plataforma | Target Framework |
|-----------|------------------|
| Android | `net10.0-android` (API 21+) |
| iOS | `net10.0-ios` (15.0+) |
| Windows | `net10.0-windows10.0.19041.0` |
| Mac Catalyst | `net10.0-maccatalyst` (15.0+) |

## Estructura

```
TiendaOnlineApp/
├── Models/
│   ├── RickAndMorty/          # Character, Episode, Location, ApiResponse
│   ├── Pokemon/               # Pokemon, PokemonListResponse, PokemonCries
│   └── TiendaOnline/          # Producto, Usuario, Pedido, DTOs
│
├── ViewModels/
│   ├── RickAndMorty/          # CharacterListVM, CharacterDetailVM
│   ├── Pokemon/               # PokemonListVM, PokemonDetailVM
│   └── TiendaOnline/          # TiendaMainVM, ProductosVM, PedidosVM
│
├── Views/
│   ├── RickAndMorty/          # CharacterListPage, CharacterDetailPage
│   ├── Pokemon/               # PokemonListPage, PokemonDetailPage
│   └── TiendaOnline/          # TiendaMainPage, ProductosPage, PedidosPage, NoServerModal
│
├── Services/
│   ├── RickAndMortyService.cs # API Rick & Morty
│   ├── PokemonService.cs      # API PokeAPI
│   └── TiendaService.cs       # API local TiendaOnline
│
├── Resources/
│   ├── Styles/
│   │   ├── Colors.xaml        # Paleta de colores pasteles
│   │   └── Styles.xaml        # Estilos globales (solo light mode)
│   ├── Fonts/
│   ├── Images/
│   └── AppIcon/
│
├── MainPage.xaml              # Dashboard principal
├── AppShell.xaml              # Navegacion por tabs
└── MauiProgram.cs             # Configuracion de servicios DI
```

## Modulos

### 1. Home (Dashboard)
- Acceso rapido a todos los modulos
- Cards con colores pasteles
- Navegacion por taps

### 2. Tienda Online
![Tienda Online](../imgTienda.jpg)

- Conexion con la API local (`localhost:5150`)
- Lista de productos con busqueda
- Historial de pedidos
- Modal de error cuando el servidor no esta disponible

### 3. Rick & Morty
![Rick & Morty](../imgrick.jpg)

- Lista de personajes con scroll infinito
- Busqueda por nombre y especie
- Detalle con imagen, status, origen, episodios
- Consumo de: `https://rickandmortyapi.com/api`

### 4. Pokedex
![Pokedex](../imgpoke.jpg)

- Lista de 1500+ Pokemon con scroll infinito
- Busqueda por nombre
- Detalle con stats, tipos, habilidades
- Boton para escuchar el cry del Pokemon (audio OGG via WebView)
- Consumo de: `https://pokeapi.co/api/v2`

## Diseno Visual

### Paleta de Colores Pasteles

| Color | Hex | Uso |
|-------|-----|-----|
| Pastel Pink | `#FFB5C2` | Acentos, errores |
| Pastel Blue | `#B5D8FF` | Info, gender |
| Pastel Green | `#B5FFBD` | Status alive, exito |
| Pastel Yellow | `#FFF3B5` | Pokemon, alerts |
| Pastel Purple | `#D4B5FF` | Rick & Morty |
| Pastel Orange | `#FFD4B5` | Pokemon list |
| Pastel Mint | `#B5FFE8` | Origin |

### Fondo
- Background: `#FAFBFF` (blanco azulado suave)
- Surface: `#F0F2FF` (lavanda claro)

### Modo
- Solo **Light Mode** forzado (sin dark mode)

## APIs Consumidas

| API | Base URL | Uso |
|-----|----------|-----|
| TiendaOnline | `http://localhost:5150` | Productos, usuarios, pedidos |
| Rick and Morty | `https://rickandmortyapi.com/api` | Personajes, episodios |
| PokeAPI | `https://pokeapi.co/api/v2` | Pokemon, cries |

## Servicios (DI)

```csharp
// MauiProgram.cs
builder.Services.AddHttpClient<RickAndMortyService>(...);
builder.Services.AddHttpClient<PokemonService>(...);
builder.Services.AddHttpClient<TiendaService>(...);
```

## Ejecucion

```bash
# Windows
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0

# Android (emulador)
dotnet build -f net10.0-android
dotnet run -f net10.0-android

# macOS
dotnet build -f net10.0-maccatalyst
dotnet run -f net10.0-maccatalyst
```

## Dependencias NuGet

| Paquete | Version | Uso |
|---------|---------|-----|
| Microsoft.Maui.Controls | Latest | Framework MAUI |
| Microsoft.Extensions.Http | 10.0.8 | IHttpClientFactory |
| Microsoft.Extensions.Logging.Debug | 10.0.0 | Debug logging |

## Arquitectura MVVM

```
┌─────────────┐     ┌──────────────┐     ┌─────────────┐
│    View      │────▶│  ViewModel   │────▶│   Service   │
│  (XAML)      │◀────│  (INotifyPC) │◀────│  (HTTP)     │
└─────────────┘     └──────────────┘     └─────────────┘
     Binding              Commands              API
```

- **View**: Solo interfaz visual, BindingContext al ViewModel
- **ViewModel**: Logica de negocio, INotifyPropertyChanged, Commands
- **Service**: Comunicacion HTTP con las APIs
