using TiendaOnline.Models;

namespace TiendaOnline.Services
{
    public class TiendaDataService
    {
        private readonly List<Producto> _productos;
        private readonly List<Usuario> _usuarios;
        private readonly List<Pedido> _pedidos;
        private int _nextProductoId = 1;
        private int _nextUsuarioId = 1;
        private int _nextPedidoId = 1;
        private int _nextItemId = 1;
        private int _nextTransaccionId = 1000;

        public TiendaDataService()
        {
            _productos = SeedProductos();
            _usuarios = SeedUsuarios();
            _pedidos = new List<Pedido>();
        }

        public string GenerateCodigoProducto()
        {
            string code;
            do
            {
                var part1 = Random.Shared.Next(1000, 9999).ToString("X");
                var part2 = Random.Shared.Next(1000, 9999).ToString("X");
                code = $"PRD-{part1}-{part2}";
            } while (_productos.Any(p => p.Codigo == code));
            return code;
        }

        public Producto? GetProductoByCodigo(string codigo) =>
            _productos.FirstOrDefault(p => p.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));

        public bool ProductoCodigoExists(string codigo, int? excludeId = null) =>
            _productos.Any(p => p.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase) && (!excludeId.HasValue || p.Id != excludeId.Value));

        public bool StockSuficiente(string codigo, int cantidad)
        {
            var producto = GetProductoByCodigo(codigo);
            return producto != null && producto.Stock >= cantidad;
        }

        public void DescontarStock(string codigo, int cantidad)
        {
            var producto = GetProductoByCodigo(codigo);
            if (producto != null) producto.Stock -= cantidad;
        }

        public void RestaurarStock(string codigo, int cantidad)
        {
            var producto = GetProductoByCodigo(codigo);
            if (producto != null) producto.Stock += cantidad;
        }

        public Pedido CrearPedido(CrearPedidoRequest request, string nombreCliente)
        {
            var pedido = new Pedido
            {
                Id = _nextPedidoId++,
                CodigoPedido = $"PED-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                UsuarioId = request.UsuarioId,
                Estado = EstadoPedido.Pendiente,
                FechaCreacion = DateTime.UtcNow
            };

            foreach (var item in request.Items)
            {
                var producto = GetProductoByCodigo(item.CodigoProducto);
                if (producto == null) continue;

                pedido.Items.Add(new PedidoItem
                {
                    Id = _nextItemId++,
                    PedidoId = pedido.Id,
                    CodigoProducto = producto.Codigo,
                    NombreProducto = producto.Nombre,
                    PrecioUnitario = producto.Precio,
                    Cantidad = item.Cantidad
                });

                DescontarStock(producto.Codigo, item.Cantidad);
            }

            pedido.Total = pedido.Items.Sum(i => i.Subtotal);
            _pedidos.Add(pedido);

            return pedido;
        }

        public Pedido? GetPedidoByCodigo(string codigo) =>
            _pedidos.FirstOrDefault(p => p.CodigoPedido.Equals(codigo, StringComparison.OrdinalIgnoreCase));

        public List<Pedido> GetAllPedidos() =>
            _pedidos.OrderByDescending(p => p.FechaCreacion).ToList();

        public PagoResponse? PagarPedido(string codigoPedido, decimal monto)
        {
            var pedido = GetPedidoByCodigo(codigoPedido);
            if (pedido == null) return null;
            if (pedido.Estado == EstadoPedido.Pagado) return null;

            pedido.Pagado += monto;

            if (pedido.Pagado >= pedido.Total)
            {
                pedido.Estado = EstadoPedido.Pagado;
                pedido.NumeroTransaccion = $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}-{_nextTransaccionId++}";
                pedido.FechaPago = DateTime.UtcNow;
            }

            return new PagoResponse
            {
                CodigoPedido = pedido.CodigoPedido,
                Estado = pedido.Estado.ToString(),
                NumeroTransaccion = pedido.NumeroTransaccion ?? "Pendiente de liquidar total",
                MontoPagado = monto,
                TotalPedido = pedido.Total,
                Mensaje = pedido.Estado == EstadoPedido.Pagado
                    ? "Pago completo. Pedido listo para entrega."
                    : $"Pago registrado. Te falta por pagar: ${pedido.Total - pedido.Pagado:N2}",
                FechaPago = pedido.FechaPago ?? DateTime.UtcNow
            };
        }

        public PedidoResponse? MapPedidoResponse(Pedido? pedido, string nombreCliente)
        {
            if (pedido == null) return null;
            return new PedidoResponse
            {
                Id = pedido.Id,
                CodigoPedido = pedido.CodigoPedido,
                NombreCliente = nombreCliente,
                Items = pedido.Items.Select(i => new DetallePedidoResponse
                {
                    CodigoProducto = i.CodigoProducto,
                    NombreProducto = i.NombreProducto ?? "",
                    PrecioUnitario = i.PrecioUnitario,
                    Cantidad = i.Cantidad,
                    Subtotal = i.Subtotal
                }).ToList(),
                Total = pedido.Total,
                Pagado = pedido.Pagado,
                FaltaPorPagar = pedido.FaltaPorPagar,
                Estado = pedido.Estado.ToString(),
                NumeroTransaccion = pedido.NumeroTransaccion,
                FechaCreacion = pedido.FechaCreacion,
                FechaPago = pedido.FechaPago
            };
        }

        // ======================== PRODUCTOS ========================

        public List<Producto> GetAllProductos() => _productos.OrderByDescending(p => p.FechaCreacion).ToList();

        public Producto? GetProductoById(int id) => _productos.FirstOrDefault(p => p.Id == id);

        public Producto AddProducto(Producto producto)
        {
            if (string.IsNullOrEmpty(producto.Codigo))
                producto.Codigo = GenerateCodigoProducto();

            producto.Id = _nextProductoId++;
            producto.FechaCreacion = DateTime.UtcNow;
            producto.FechaActualizacion = DateTime.UtcNow;
            _productos.Add(producto);
            return producto;
        }

        public bool UpdateProducto(int id, Producto producto)
        {
            var existing = _productos.FirstOrDefault(p => p.Id == id);
            if (existing == null) return false;

            existing.Nombre = producto.Nombre;
            existing.Descripcion = producto.Descripcion;
            existing.Precio = producto.Precio;
            existing.Stock = producto.Stock;
            existing.Categoria = producto.Categoria;
            existing.FechaActualizacion = DateTime.UtcNow;

            if (producto.ImagenUrl != null)
                existing.ImagenUrl = producto.ImagenUrl;

            return true;
        }

        public bool DeleteProducto(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null) return false;
            _productos.Remove(producto);
            return true;
        }

        // ======================== USUARIOS ========================

        public List<Usuario> GetAllUsuarios() => _usuarios.OrderByDescending(u => u.FechaCreacion).ToList();

        public Usuario? GetUsuarioById(int id) => _usuarios.FirstOrDefault(u => u.Id == id);

        public Usuario AddUsuario(Usuario usuario)
        {
            usuario.Id = _nextUsuarioId++;
            usuario.FechaCreacion = DateTime.UtcNow;
            usuario.FechaActualizacion = DateTime.UtcNow;
            _usuarios.Add(usuario);
            return usuario;
        }

        public bool UpdateUsuario(int id, Usuario usuario)
        {
            var existing = _usuarios.FirstOrDefault(u => u.Id == id);
            if (existing == null) return false;

            existing.Nombre = usuario.Nombre;
            existing.Apellido = usuario.Apellido;
            existing.Email = usuario.Email;
            existing.Telefono = usuario.Telefono;
            existing.Direccion = usuario.Direccion;
            existing.Activo = usuario.Activo;
            existing.FechaActualizacion = DateTime.UtcNow;

            if (usuario.AvatarUrl != null)
                existing.AvatarUrl = usuario.AvatarUrl;

            return true;
        }

        public bool DeleteUsuario(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario == null) return false;
            _usuarios.Remove(usuario);
            return true;
        }

        public bool EmailExists(string email, int? excludeId = null) =>
            _usuarios.Any(u => u.Email == email && (!excludeId.HasValue || u.Id != excludeId.Value));

        // ======================== SEED DATA ========================

        private List<Producto> SeedProductos()
        {
            _nextProductoId = 25;
            return new List<Producto>
            {
                new() { Id = 1,  Codigo = "PRD-A1F3-7B2C", Nombre = "Laptop HP Pavilion", Descripcion = "Laptop 15.6 pulgadas, Intel Core i7, 16GB RAM, 512GB SSD", Precio = 24999.99m, Stock = 25, Categoria = "Computadoras", FechaCreacion = DateTime.UtcNow.AddDays(-60), FechaActualizacion = DateTime.UtcNow.AddDays(-60) },
                new() { Id = 2,  Codigo = "PRD-C4E8-1D9A", Nombre = "Laptop Dell XPS 15", Descripcion = "Laptop 15 pulgadas OLED, Intel Core i9, 32GB RAM, 1TB SSD", Precio = 32999.99m, Stock = 15, Categoria = "Computadoras", FechaCreacion = DateTime.UtcNow.AddDays(-58), FechaActualizacion = DateTime.UtcNow.AddDays(-58) },
                new() { Id = 3,  Codigo = "PRD-F6B2-3E5D", Nombre = "Laptop MacBook Air M3", Descripcion = "Laptop 13.6 pulgadas, chip M3, 16GB RAM, 512GB SSD", Precio = 27999.99m, Stock = 20, Categoria = "Computadoras", FechaCreacion = DateTime.UtcNow.AddDays(-55), FechaActualizacion = DateTime.UtcNow.AddDays(-55) },
                new() { Id = 4,  Codigo = "PRD-2A7C-9F1B", Nombre = "Mouse Logitech MX Master 3S", Descripcion = "Mouse inalambrico ergonomico con conexion Bluetooth y USB", Precio = 1299.99m, Stock = 150, Categoria = "Perifericos", FechaCreacion = DateTime.UtcNow.AddDays(-50), FechaActualizacion = DateTime.UtcNow.AddDays(-50) },
                new() { Id = 5,  Codigo = "PRD-8D4E-6C3A", Nombre = "Mouse Razer DeathAdder V3", Descripcion = "Mouse gaming ergonomico 30000 DPI", Precio = 1599.99m, Stock = 90, Categoria = "Perifericos", FechaCreacion = DateTime.UtcNow.AddDays(-48), FechaActualizacion = DateTime.UtcNow.AddDays(-48) },
                new() { Id = 6,  Codigo = "PRD-5F9B-2A8D", Nombre = "Teclado Mecanico Redragon", Descripcion = "Teclado mecanico RGB switches Cherry MX Blue", Precio = 1899.99m, Stock = 80, Categoria = "Perifericos", FechaCreacion = DateTime.UtcNow.AddDays(-45), FechaActualizacion = DateTime.UtcNow.AddDays(-45) },
                new() { Id = 7,  Codigo = "PRD-3C1A-7E6F", Nombre = "Teclado Keychron Q1 Pro", Descripcion = "Teclado mecanico inalambrico gasket mount 75%", Precio = 3499.99m, Stock = 40, Categoria = "Perifericos", FechaCreacion = DateTime.UtcNow.AddDays(-43), FechaActualizacion = DateTime.UtcNow.AddDays(-43) },
                new() { Id = 8,  Codigo = "PRD-9E5D-4B7C", Nombre = "Monitor Samsung 27 4K", Descripcion = "Monitor IPS 27 pulgadas resolucion 4K UHD", Precio = 5999.99m, Stock = 30, Categoria = "Monitores", FechaCreacion = DateTime.UtcNow.AddDays(-40), FechaActualizacion = DateTime.UtcNow.AddDays(-40) },
                new() { Id = 9,  Codigo = "PRD-7A3F-8C2E", Nombre = "Monitor LG UltraWide 34", Descripcion = "Monitor Curvo 34 pulgadas WQHD 160Hz", Precio = 8999.99m, Stock = 18, Categoria = "Monitores", FechaCreacion = DateTime.UtcNow.AddDays(-38), FechaActualizacion = DateTime.UtcNow.AddDays(-38) },
                new() { Id = 10, Codigo = "PRD-4B8C-1A5F", Nombre = "Monitor ASUS ROG 27", Descripcion = "Monitor Gaming 27 pulgadas 240Hz 1ms", Precio = 7499.99m, Stock = 22, Categoria = "Monitores", FechaCreacion = DateTime.UtcNow.AddDays(-35), FechaActualizacion = DateTime.UtcNow.AddDays(-35) },
                new() { Id = 11, Codigo = "PRD-6D2E-9B4A", Nombre = "Audifonos Sony WH-1000XM5", Descripcion = "Audifonos inalambricos con cancelacion de ruido", Precio = 4499.99m, Stock = 60, Categoria = "Audio", FechaCreacion = DateTime.UtcNow.AddDays(-33), FechaActualizacion = DateTime.UtcNow.AddDays(-33) },
                new() { Id = 12, Codigo = "PRD-1F7A-3D8C", Nombre = "Audifonos AirPods Pro 2", Descripcion = "Audifonos inalambricos Apple con cancelacion activa", Precio = 3999.99m, Stock = 75, Categoria = "Audio", FechaCreacion = DateTime.UtcNow.AddDays(-30), FechaActualizacion = DateTime.UtcNow.AddDays(-30) },
                new() { Id = 13, Codigo = "PRD-8B5C-2F6E", Nombre = "Bocina JBL Charge 5", Descripcion = "Bocina portatil inalambrica resistente al agua IP67", Precio = 2499.99m, Stock = 100, Categoria = "Audio", FechaCreacion = DateTime.UtcNow.AddDays(-28), FechaActualizacion = DateTime.UtcNow.AddDays(-28) },
                new() { Id = 14, Codigo = "PRD-3A9D-7C1B", Nombre = "Webcam Logitech C920", Descripcion = "Webcam Full HD 1080p con microfono integrado", Precio = 999.99m, Stock = 120, Categoria = "Perifericos", FechaCreacion = DateTime.UtcNow.AddDays(-25), FechaActualizacion = DateTime.UtcNow.AddDays(-25) },
                new() { Id = 15, Codigo = "PRD-5E4B-8A2F", Nombre = "Webcam Elgato Facecam MK.2", Descripcion = "Webcam 1080p60 con sensor Sony STARVIS", Precio = 2999.99m, Stock = 35, Categoria = "Perifericos", FechaCreacion = DateTime.UtcNow.AddDays(-23), FechaActualizacion = DateTime.UtcNow.AddDays(-23) },
                new() { Id = 16, Codigo = "PRD-2C6F-4D9A", Nombre = "Tablet iPad Air M2", Descripcion = "Tablet 11 pulgadas chip M2, 128GB", Precio = 14999.99m, Stock = 40, Categoria = "Tablets", FechaCreacion = DateTime.UtcNow.AddDays(-20), FechaActualizacion = DateTime.UtcNow.AddDays(-20) },
                new() { Id = 17, Codigo = "PRD-9A1D-5E7B", Nombre = "Tablet Samsung Galaxy Tab S9", Descripcion = "Tablet 11 pulgadas AMOLED, 128GB, S Pen incluido", Precio = 12999.99m, Stock = 30, Categoria = "Tablets", FechaCreacion = DateTime.UtcNow.AddDays(-18), FechaActualizacion = DateTime.UtcNow.AddDays(-18) },
                new() { Id = 18, Codigo = "PRD-4F3A-8B6C", Nombre = "Disco Duro SSD Samsung 990 Pro", Descripcion = "SSD NVMe 2TB PCIe Gen 4", Precio = 3499.99m, Stock = 80, Categoria = "Almacenamiento", FechaCreacion = DateTime.UtcNow.AddDays(-15), FechaActualizacion = DateTime.UtcNow.AddDays(-15) },
                new() { Id = 19, Codigo = "PRD-7C8B-1F4D", Nombre = "Disco Duro Externo WD 4TB", Descripcion = "Disco duro portatil USB 3.0 4TB", Precio = 1999.99m, Stock = 65, Categoria = "Almacenamiento", FechaCreacion = DateTime.UtcNow.AddDays(-13), FechaActualizacion = DateTime.UtcNow.AddDays(-13) },
                new() { Id = 20, Codigo = "PRD-6A2E-9C5F", Nombre = "Memoria RAM Corsair Vengeance 32GB", Descripcion = "RAM DDR5 5600MHz 2x16GB", Precio = 2199.99m, Stock = 100, Categoria = "Componentes", FechaCreacion = DateTime.UtcNow.AddDays(-10), FechaActualizacion = DateTime.UtcNow.AddDays(-10) },
                new() { Id = 21, Codigo = "PRD-3D7F-2A8E", Nombre = "Fuente de Poder Corsair RM850x", Descripcion = "Fuente 850W 80 Plus Gold modular", Precio = 2499.99m, Stock = 45, Categoria = "Componentes", FechaCreacion = DateTime.UtcNow.AddDays(-8), FechaActualizacion = DateTime.UtcNow.AddDays(-8) },
                new() { Id = 22, Codigo = "PRD-8C1B-6D4A", Nombre = "Tarjeta de Video RTX 4070", Descripcion = "GPU NVIDIA GeForce RTX 4070 12GB GDDR6X", Precio = 12999.99m, Stock = 12, Categoria = "Componentes", FechaCreacion = DateTime.UtcNow.AddDays(-5), FechaActualizacion = DateTime.UtcNow.AddDays(-5) },
                new() { Id = 23, Codigo = "PRD-5B9E-3F7C", Nombre = "Procesador AMD Ryzen 9 7900X", Descripcion = "CPU 12 nucleos 24 hilos 4.7GHz AM5", Precio = 8999.99m, Stock = 18, Categoria = "Componentes", FechaCreacion = DateTime.UtcNow.AddDays(-3), FechaActualizacion = DateTime.UtcNow.AddDays(-3) },
                new() { Id = 24, Codigo = "PRD-2E4C-8A1D", Nombre = "Silla Gamer Secretlab Titan", Descripcion = "Silla ergonomica gaming tamanio XL cuero sintetico", Precio = 9999.99m, Stock = 25, Categoria = "Muebles", FechaCreacion = DateTime.UtcNow.AddDays(-1), FechaActualizacion = DateTime.UtcNow.AddDays(-1) }
            };
        }

        private List<Usuario> SeedUsuarios()
        {
            _nextUsuarioId = 25;
            return new List<Usuario>
            {
                new() { Id = 1, Nombre = "Carlos", Apellido = "Garcia Lopez", Email = "carlos.garcia@email.com", Telefono = "5551234567", Direccion = "Av. Reforma 123, Ciudad de Mexico", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-90), FechaActualizacion = DateTime.UtcNow.AddDays(-90) },
                new() { Id = 2, Nombre = "Maria", Apellido = "Rodriguez Perez", Email = "maria.rodriguez@email.com", Telefono = "5559876543", Direccion = "Calle Juarez 456, Guadalajara", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-85), FechaActualizacion = DateTime.UtcNow.AddDays(-85) },
                new() { Id = 3, Nombre = "Juan", Apellido = "Martinez Sanchez", Email = "juan.martinez@email.com", Telefono = "5554567890", Direccion = "Blvd. Insurgentes 789, Monterrey", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-80), FechaActualizacion = DateTime.UtcNow.AddDays(-80) },
                new() { Id = 4, Nombre = "Ana", Apellido = "Hernandez Diaz", Email = "ana.hernandez@email.com", Telefono = "5553216549", Direccion = "Calle Hidalgo 321, Puebla", Activo = false, FechaCreacion = DateTime.UtcNow.AddDays(-75), FechaActualizacion = DateTime.UtcNow.AddDays(-75) },
                new() { Id = 5, Nombre = "Roberto", Apellido = "Flores Mendoza", Email = "roberto.flores@email.com", Telefono = "5556541230", Direccion = "Av. Universidad 654, Queretaro", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-70), FechaActualizacion = DateTime.UtcNow.AddDays(-70) },
                new() { Id = 6, Nombre = "Laura", Apellido = "Torres Ramirez", Email = "laura.torres@email.com", Telefono = "5557894561", Direccion = "Calle Morelos 321, Toluca", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-65), FechaActualizacion = DateTime.UtcNow.AddDays(-65) },
                new() { Id = 7, Nombre = "Miguel", Apellido = "Sanchez Vargas", Email = "miguel.sanchez@email.com", Telefono = "5551472583", Direccion = "Blvd. Lopez Mateos 987, Leon", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-60), FechaActualizacion = DateTime.UtcNow.AddDays(-60) },
                new() { Id = 8, Nombre = "Sofia", Apellido = "Ramirez Ortega", Email = "sofia.ramirez@email.com", Telefono = "5553698521", Direccion = "Av. Insurgentes Sur 159, Coyoacan", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-55), FechaActualizacion = DateTime.UtcNow.AddDays(-55) },
                new() { Id = 9, Nombre = "Fernando", Apellido = "Cruz Jimenez", Email = "fernando.cruz@email.com", Telefono = "5552587413", Direccion = "Calle Independencia 753, Puebla", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-50), FechaActualizacion = DateTime.UtcNow.AddDays(-50) },
                new() { Id = 10, Nombre = "Isabella", Apellido = "Morales Rios", Email = "isabella.morales@email.com", Telefono = "5559514862", Direccion = "Av. Juarez 852, Guanajuato", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-45), FechaActualizacion = DateTime.UtcNow.AddDays(-45) },
                new() { Id = 11, Nombre = "Diego", Apellido = "Vargas Luna", Email = "diego.vargas@email.com", Telefono = "5557531598", Direccion = "Calle Allende 147, San Miguel de Allende", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-42), FechaActualizacion = DateTime.UtcNow.AddDays(-42) },
                new() { Id = 12, Nombre = "Valentina", Apellido = "Reyes Castillo", Email = "valentina.reyes@email.com", Telefono = "5558529634", Direccion = "Blvd. Durango 369, Durango", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-39), FechaActualizacion = DateTime.UtcNow.AddDays(-39) },
                new() { Id = 13, Nombre = "Andres", Apellido = "Ortiz Delgado", Email = "andres.ortiz@email.com", Telefono = "5551597538", Direccion = "Av. Hidalgo 258, Chihuahua", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-36), FechaActualizacion = DateTime.UtcNow.AddDays(-36) },
                new() { Id = 14, Nombre = "Camila", Apellido = "Gutierrez Perez", Email = "camila.gutierrez@email.com", Telefono = "5553571596", Direccion = "Calle Reforma 486, Oaxaca", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-33), FechaActualizacion = DateTime.UtcNow.AddDays(-33) },
                new() { Id = 15, Nombre = "Ricardo", Apellido = "Mendoza Salazar", Email = "ricardo.mendoza@email.com", Telefono = "5559517532", Direccion = "Blvd. Aviacion 951, Veracruz", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-30), FechaActualizacion = DateTime.UtcNow.AddDays(-30) },
                new() { Id = 16, Nombre = "Daniela", Apellido = "Herrera Flores", Email = "daniela.herrera@email.com", Telefono = "5554561237", Direccion = "Av. Constituyentes 753, Tijuana", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-27), FechaActualizacion = DateTime.UtcNow.AddDays(-27) },
                new() { Id = 17, Nombre = "Alejandro", Apellido = "Dominguez Cruz", Email = "alejandro.dominguez@email.com", Telefono = "5556543210", Direccion = "Calle 5 de Mayo 159, Merida", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-24), FechaActualizacion = DateTime.UtcNow.AddDays(-24) },
                new() { Id = 18, Nombre = "Paula", Apellido = "Nunez Rivera", Email = "paula.nunez@email.com", Telefono = "5557896541", Direccion = "Blvd. Agua Caliente 852, Tijuana", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-21), FechaActualizacion = DateTime.UtcNow.AddDays(-21) },
                new() { Id = 19, Nombre = "Jorge", Apellido = "Silva Aguilar", Email = "jorge.silva@email.com", Telefono = "5553217894", Direccion = "Av. Tamaulipas 369, Tampico", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-18), FechaActualizacion = DateTime.UtcNow.AddDays(-18) },
                new() { Id = 20, Nombre = "Gabriela", Apellido = "Ruiz Campos", Email = "gabriela.ruiz@email.com", Telefono = "5556549871", Direccion = "Calle Obregon 741, Culiacan", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-15), FechaActualizacion = DateTime.UtcNow.AddDays(-15) },
                new() { Id = 21, Nombre = "Hector", Apellido = "Bautista Leon", Email = "hector.bautista@email.com", Telefono = "5554567893", Direccion = "Blvd. Solidaridad 258, Aguascalientes", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-12), FechaActualizacion = DateTime.UtcNow.AddDays(-12) },
                new() { Id = 22, Nombre = "Natalia", Apellido = "Medina Rojas", Email = "natalia.medina@email.com", Telefono = "5551234568", Direccion = "Av. Reforma 963, Saltillo", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-9), FechaActualizacion = DateTime.UtcNow.AddDays(-9) },
                new() { Id = 23, Nombre = "Sergio", Apellido = "Ibarra Padilla", Email = "sergio.ibarra@email.com", Telefono = "5557891234", Direccion = "Calle Zaragoza 147, Zacatecas", Activo = false, FechaCreacion = DateTime.UtcNow.AddDays(-6), FechaActualizacion = DateTime.UtcNow.AddDays(-6) },
                new() { Id = 24, Nombre = "Mariana", Apellido = "Camacho Velazquez", Email = "mariana.camacho@email.com", Telefono = "5553216540", Direccion = "Blvd. Morelos 852, Morelia", Activo = true, FechaCreacion = DateTime.UtcNow.AddDays(-3), FechaActualizacion = DateTime.UtcNow.AddDays(-3) }
            };
        }
    }
}
