# TiendaOnline - Backend API

API REST para sistema de tienda online construida con ASP.NET Core 10.0.

## Descripcion

Backend que provee endpoints REST para la gestion de productos, usuarios y pedidos de una tienda online. Los datos se almacenan en memoria (sin base de datos) para fines academicos.

## Tecnologias

- ASP.NET Core 10.0
- MVC + Web API
- C# 13
- Datos en memoria (singleton)

## Estructura

```
TiendaOnline/
├── Controllers/                 # Controllers MVC (retornan vistas HTML)
│   ├── HomeController.cs
│   ├── ProductosController.cs
│   ├── UsuariosController.cs
│   └── PedidosController.cs
│
├── Controllers/Api/             # Controllers API (retornan JSON)
│   ├── ProductosController.cs   # CRUD Productos
│   ├── UsuariosController.cs    # CRUD Usuarios
│   └── PedidosController.cs     # Gestion de Pedidos
│
├── Models/
│   ├── Producto.cs              # Entidad Producto
│   ├── Usuario.cs               # Entidad Usuario
│   ├── Pedido.cs                # Entidad Pedido + DTOs
│   ├── PedidoItem.cs            # Item del pedido
│   └── Dtos.cs                  # Request/Response DTOs
│
├── Services/
│   └── TiendaDataService.cs     # Servicio de datos en memoria
│
├── Views/                       # Vistas Razor (MVC)
├── wwwroot/                     # Archivos estaticos
├── Program.cs                   # Configuracion de la app
└── Properties/
    └── launchSettings.json      # Puertos de configuracion
```

## Endpoints API

### Productos

| Metodo | Ruta | Descripcion | Body |
|--------|------|-------------|------|
| `GET` | `/api/Productos` | Listar todos los productos | - |
| `GET` | `/api/Productos/{id}` | Obtener producto por ID | - |
| `POST` | `/api/Productos` | Crear producto | FormData (nombre, precio, stock, imagen) |
| `PUT` | `/api/Productos/{id}` | Actualizar producto | FormData |
| `DELETE` | `/api/Productos/{id}` | Eliminar producto | - |

### Usuarios

| Metodo | Ruta | Descripcion | Body |
|--------|------|-------------|------|
| `GET` | `/api/Usuarios` | Listar todos los usuarios | - |
| `GET` | `/api/Usuarios/{id}` | Obtener usuario por ID | - |
| `POST` | `/api/Usuarios` | Crear usuario | FormData (nombre, apellido, email, avatar) |
| `PUT` | `/api/Usuarios/{id}` | Actualizar usuario | FormData |
| `DELETE` | `/api/Usuarios/{id}` | Eliminar usuario | - |

### Pedidos

| Metodo | Ruta | Descripcion | Body |
|--------|------|-------------|------|
| `GET` | `/api/Pedidos` | Listar todos los pedidos | - |
| `GET` | `/api/Pedidos/{codigo}` | Obtener pedido por codigo | - |
| `POST` | `/api/Pedidos` | Crear pedido | JSON: `{ usuarioId, items[] }` |
| `POST` | `/api/Pedidos/{codigo}/pagar` | Pagar pedido | JSON: `{ monto }` |

## Modelos

### Producto
```json
{
  "id": 1,
  "codigo": "PRD-2E4C-8A1D",
  "nombre": "Laptop Gamer ASUS",
  "descripcion": "Laptop gaming 16GB RAM",
  "precio": 1299.99,
  "stock": 15,
  "categoria": "Computadoras",
  "imagenUrl": "/uploads/productos/xxx.jpg",
  "fechaCreacion": "2026-05-30T00:00:00"
}
```

### Usuario
```json
{
  "id": 1,
  "nombre": "Juan",
  "apellido": "Perez",
  "email": "juan@email.com",
  "telefono": "555-0101",
  "direccion": "Calle Principal 123",
  "avatarUrl": "/uploads/avatars/xxx.jpg",
  "activo": true
}
```

### Pedido
```json
{
  "id": 1,
  "codigoPedido": "PED-20260530-1234",
  "nombreCliente": "Juan Perez",
  "items": [
    {
      "codigoProducto": "PRD-2E4C-8A1D",
      "nombreProducto": "Laptop Gamer ASUS",
      "precioUnitario": 1299.99,
      "cantidad": 1,
      "subtotal": 1299.99
    }
  ],
  "total": 1299.99,
  "pagado": 0,
  "faltaPorPagar": 1299.99,
  "estado": "Pendiente"
}
```

## Seed Data

El servicio incluye datos iniciales:
- **24 productos** en categorias: Computadoras, Perifericos, Monitores, Audio, Tablets, Almacenamiento, Componentes, Muebles
- **24 usuarios** (2 inactivos para pruebas)
- **0 pedidos** (se crean dinamicamente)

## Configuracion de Puertos

En `Properties/launchSettings.json`:

| Perfil | Puerto | URL |
|--------|--------|-----|
| `http` | 5150 | `http://0.0.0.0:5150` |
| `https` | 7112 | `https://0.0.0.0:7112` |

## Ejecucion

```bash
# Con perfil HTTP (recomendado para desarrollo)
dotnet run --profile http

# Con perfil HTTPS
dotnet run --profile https
```

## CORS

Habilitado para permitir conexiones desde cualquier origen (necesario para la app mobile):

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
```

## Dependencias NuGet

- `Microsoft.EntityFrameworkCore.InMemory` (referenciado, no utilizado)
