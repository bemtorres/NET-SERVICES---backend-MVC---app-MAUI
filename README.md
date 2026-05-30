# Proyecto MVC - Tienda Online

Sistema completo de tienda online con backend ASP.NET Core y frontend mobile en .NET MAUI.

## Capturas del Sistema

### Tienda Online
![Tienda Online](imgTienda.jpg)

### Rick & Morty
![Rick & Morty](imgrick.jpg)

### Pokedex
![Pokedex](imgpoke.jpg)

## Arquitectura del Sistema

```
┌─────────────────────────────────────────────────────────────────┐
│                        SISTEMA COMPLETO                         │
├─────────────────────────┬───────────────────────────────────────┤
│      BACKEND (API)      │        FRONTEND (Mobile)              │
│      TiendaOnline       │        TiendaOnlineApp                │
│                         │                                       │
│  ASP.NET Core MVC + API │  .NET MAUI (Android/iOS/Windows)     │
│  Puerto: 5150 (HTTP)    │                                       │
│  Puerto: 7112 (HTTPS)   │  ┌─────────────────────────────────┐ │
│                         │  │ 4 Mini-Proyectos:                │ │
│  ┌───────────────────┐  │  │  • Tienda Online (API local)    │ │
│  │ Controllers/Api/  │  │  │  • Rick & Morty (API externa)   │ │
│  │  • Productos      │──┼──│  • Pokedex (API externa)        │ │
│  │  • Usuarios       │  │  │  • Home (menu principal)        │ │
│  │  • Pedidos        │  │  └─────────────────────────────────┘ │
│  └───────────────────┘  │                                       │
│                         │  Estilo: Colores pasteles             │
│  Datos: En memoria      │  Modo: Solo light mode                │
│  (TiendaDataService)    │                                       │
└─────────────────────────┴───────────────────────────────────────┘
```

## Componentes

| Proyecto | Tecnologia | Descripcion |
|----------|-----------|-------------|
| `TiendaOnline/` | ASP.NET Core 10.0 | Backend API con MVC, gestion de productos, usuarios y pedidos |
| `TiendaOnlineApp/` | .NET MAUI 10.0 | App mobile multiplataforma con 4 secciones |

## Funcionalidades

### Backend (TiendaOnline)
- API REST completa para productos, usuarios y pedidos
- CRUD completo con upload de imagenes
- Sistema de pedidos con pagos parciales
- Datos en memoria con seed data (24 productos, 24 usuarios)

### Frontend (TiendaOnlineApp)
- **Home**: Dashboard con acceso rapido a todos los modulos
- **Tienda Online**: Conexion con la API local (productos, pedidos)
- **Rick & Morty**: Explorador de personajes con scroll infinito
- **Pokedex**: Catalogo de Pokemon con busqueda y cries de audio

## Requisitos

- .NET 10.0 SDK
- Visual Studio 2022 con workload .NET MAUI
- Para Android: Android SDK API 21+
- Para Windows: Windows 10.0.17763.0+

## Inicio Rapido

```bash
# 1. Clonar el repositorio
git clone <url-del-repositorio>

# 2. Iniciar el backend
cd TiendaOnline/TiendaOnline
dotnet run --profile http

# 3. En otra terminal, iniciar la app
cd TiendaOnlineApp/TiendaOnlineApp
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```

## Estructura del Repositorio

```
Proyecto mvc - mobile/
├── TiendaOnline/                    # Backend ASP.NET Core
│   ├── Controllers/                 # Controllers MVC (vistas)
│   ├── Controllers/Api/             # Controllers API (JSON)
│   ├── Models/                      # Entidades y DTOs
│   ├── Services/                    # TiendaDataService
│   └── Properties/                  # launchSettings.json
│
├── TiendaOnlineApp/                 # Frontend .NET MAUI
│   └── TiendaOnlineApp/
│       ├── Models/
│       │   ├── RickAndMorty/        # Modelos API Rick & Morty
│       │   ├── Pokemon/             # Modelos API PokeAPI
│       │   └── TiendaOnline/        # Modelos API local
│       ├── ViewModels/
│       │   ├── RickAndMorty/        # VMs Rick & Morty
│       │   ├── Pokemon/             # VMs Pokemon
│       │   └── TiendaOnline/        # VMs Tienda local
│       ├── Views/
│       │   ├── RickAndMorty/        # Vistas Rick & Morty
│       │   ├── Pokemon/             # Vistas Pokemon
│       │   └── TiendaOnline/        # Vistas Tienda local
│       └── Services/                # Servicios HTTP
│
├── imgTienda.jpg                    # Captura modulo Tienda
├── imgrick.jpg                      # Captura modulo Rick & Morty
├── imgpoke.jpg                      # Captura modulo Pokedex
├── README.md                        # Este archivo
├── README-TiendaOnline.md           # Documentacion backend
├── README-TiendaOnlineApp.md        # Documentacion frontend
└── README-Conexion.md               # Guia de conexion
```

## Licencia

Proyecto academico - Universidad
