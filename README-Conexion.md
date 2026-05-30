# Guia de Conexion: Backend a Frontend

Guia paso a paso para conectar la app mobile (TiendaOnlineApp) con la API backend (TiendaOnline).

## Arquitectura de Conexion

```
┌──────────────────┐         HTTP          ┌──────────────────┐
│   APP MAUI       │ ─────────────────────▶│   API ASP.NET    │
│   (Frontend)     │◀───────────────────── │   (Backend)      │
│                  │       JSON Response   │                  │
│  Puerto: N/A     │                       │  Puerto: 5150    │
│  (es cliente)    │                       │  (es servidor)   │
└──────────────────┘                       └──────────────────┘
```

## Paso 1: Configurar el Backend

### 1.1 Verificar puertos

Abrir `TiendaOnline/Properties/launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://0.0.0.0:5150"
    },
    "https": {
      "applicationUrl": "https://0.0.0.0:7112;http://0.0.0.0:5150"
    }
  }
}
```

**Importante**: El backend debe escuchar en `0.0.0.0` (todas las interfaces) para aceptar conexiones externas.

### 1.2 Verificar CORS

En `TiendaOnline/Program.cs` debe estar configurado CORS:

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ... despues de app.UseRouting():
app.UseCors();
```

### 1.3 Deshabilitar HTTPS redirect (opcional)

Para desarrollo, comentar la redireccion HTTPS para evitar problemas con certificados auto-firmados:

```csharp
// app.UseHttpsRedirection();  // Comentado para desarrollo
```

### 1.4 Iniciar el backend

```bash
cd TiendaOnline/TiendaOnline
dotnet run --profile http
```

Verificar que funcione:
```
Abrir navegador: http://localhost:5150/api/Productos
Debe mostrar JSON con 24 productos
```

## Paso 2: Configurar el Frontend

### 2.1 Configurar URL de conexion

En `MauiProgram.cs`, la URL depende de la plataforma:

```csharp
builder.Services.AddHttpClient<TiendaService>(client =>
{
#if WINDOWS
    // Windows Desktop: localhost funciona directamente
    client.BaseAddress = new Uri("http://localhost:5150");
#elif ANDROID
    // Android Emulator: 10.0.2.2 = localhost del host
    client.BaseAddress = new Uri("http://10.0.2.2:5150");
#else
    // iOS/Mac/Dispositivo real: IP de la computadora
    client.BaseAddress = new Uri("http://192.168.1.89:5150");
#endif
    client.Timeout = TimeSpan.FromSeconds(5);
});
```

### 2.2 Obtener la IP (para dispositivos reales)

```bash
# En Windows CMD:
ipconfig

# Buscar: Adaptador de LAN inalámbrica Wi-Fi
# Dirección IPv4: 192.168.X.X
```

Usar esa IP en el `#else` del `MauiProgram.cs`.

## Paso 3: Probar la Conexion

### 3.1 Iniciar el backend primero

```bash
cd TiendaOnline/TiendaOnline
dotnet run --profile http
```

### 3.2 Iniciar la app

```bash
cd TiendaOnlineApp/TiendaOnlineApp

# Windows
dotnet run -f net10.0-windows10.0.19041.0

# Android
dotnet run -f net10.0-android
```

### 3.3 Verificar en la app

1. Ir al tab **"Tienda"**
2. Si funciona: muestra dashboard con "24 Productos", "24 Usuarios"
3. Si no funciona: muestra modal **"Servidor no disponible"**

## Paso 4: Solucionar Problemas

### Error: "Servidor no disponible"

**Causa**: La app no puede conectar con la API.

**Soluciones**:

1. **Verificar que el backend este corriendo**
   ```bash
   # En el navegador:
   http://localhost:5150/api/Productos
   ```

2. **Verificar la IP correcta**
   ```bash
   ipconfig
   # Usar la IPv4 mostrada
   ```

3. **Verificar CORS**
   - Backend debe tener `AllowAnyOrigin()`

4. **Verificar firewall**
   - Windows Firewall puede bloquear puertos
   - Agregar excepcion para puerto 5150

### Error: "SSL/TLS"

**Causa**: Redireccion HTTPS con certificado no confiable.

**Solucion**: Comentar `app.UseHttpsRedirection()` en el backend.

### Error: "Timeout"

**Causa**: La conexion tarda mas de 5 segundos.

**Solucion**: Verificar que ambos esten en la misma red WiFi.

## Diagrama de Flujo de Conexion

```
┌─────────────┐
│  App MAUI   │
│  tab "Tienda"│
└──────┬──────┘
       │
       ▼
┌─────────────────┐
│ CheckConnection │
│   GET /api/     │
│   Productos     │
└──────┬──────────┘
       │
       ├─── 200 OK ──────▶ Dashboard con stats
       │
       └─── Error ────────▶ Modal "Servidor no disponible"
                              │
                              ▼
                         Boton "Reintentar"
                              │
                              ▼
                         Repetir CheckConnection
```

## URLs de Prueba

| Plataforma | URL del Backend |
|-----------|----------------|
| Windows Desktop | `http://localhost:5150` |
| Android Emulator | `http://10.0.2.2:5150` |
| Android Dispositivo Real | `http://192.168.1.89:5150` |
| iOS Simulator | `http://localhost:5150` |
| iOS Dispositivo Real | `http://192.168.1.89:5150` |

## Comandos Rapidos

```bash
# Terminal 1: Backend
cd TiendaOnline/TiendaOnline && dotnet run --profile http

# Terminal 2: Frontend (Windows)
cd TiendaOnlineApp/TiendaOnlineApp && dotnet run -f net10.0-windows10.0.19041.0

# Verificar API funciona:
# Abrir: http://localhost:5150/api/Productos
```
