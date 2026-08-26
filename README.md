# .NET 10 Web API

## Descripción general
API REST construida con .NET 10 que proporciona funcionalidades de autenticación, gestión de usuarios, categorías y productos con aislamiento por usuario. Incluye seguridad completa con JWT Bearer tokens, refresco de tokens, hashing de contraseñas con BCrypt y validación de estado de cuenta.

---

## Características Principales

### Autenticación y Autorización
- **Registro de usuarios** (`POST /api/auth/register`): Creación de cuenta con nombre, email y password hasheado con BCrypt
- **Inicio de sesión** (`POST /api/auth/login`): Autenticación que devuelve `access_token` y `refresh_token`
- **Refresh token** (`POST /api/auth/refresh-token`): Renovación del access token usando el refresh token
- **Cierre de sesión** (`POST /api/auth/logout`): Revoca todos los refresh tokens activos
- **Cambio de contraseña** (`POST /api/auth/change-password`): Requiere contraseña actual, permite actualizar
- **Usuario actual** (`GET /api/auth/show_user`): Obtiene información del usuario autenticado

### Controlador de Categorías
- **Obtener todas** (`GET /api/categorias`): Lista disponible (acceso público)

### Controlador de Productos
- **Obtener todos** (`GET /api/productos`): Productos del usuario autenticado
- **Obtener uno** (`GET /api/productos/{id}`): Producto específico del usuario
- **Crear** (`POST /api/productos`): Nuevo producto (asigna automáticamente el usuario dueño)
- **Actualizar** (`PUT /api/productos/{id}`): Actualizar producto existente
- **Eliminar** (`DELETE /api/productos/{id}`): Eliminar producto

### Seguridad
- **JWT Bearer Authentication**: Tokens con validador de issuer, audience y lifetime
- **Refresh Token Flow**: Sistema de renovación de tokens con expiración de 7 días
- **BCrypt password hashing**: Contraseñas nunca almacenadas en texto plano
- **Role-based access**: Roles "Usuario" y "Admin"
- **Account status validation**: Verificación de `IsActive` y `IsVerified`
- **User isolation**: Los usuarios solo pueden acceder a sus propios productos

### Documentación API
- **Swagger/OpenAPI**: Documentación interactiva (solo en desarrollo)
- Security definitions configuradas para JWT Bearer en header Authorization

---

## Tecnología Stack

- **Runtime**: .NET 10 (net10.0)
- **Base de datos**: PostgreSQL (via Npghql.EntityFrameworkCore)
- **ORM**: Entity Framework Core
- **Autenticación**: JWT Bearer (Microsoft.AspNetCore.Authentication.JwtBearer)
- **Hashed passwords**: BCrypt.Net-Next
- **Documentación**: Swashbuckle.AspNetCore

---

## Configuración

### Requisitos previos
- .NET 10 SDK
- PostgreSQL server running

### Configuración de base de datos
Connection string en `appsettings.json`:
```json
"DefaultConnection": "Host=localhost;Port=5432;Database=net_api;Username=root;Password=1234"
```

### Configuración JWT
Configurable en `appsettings.json`:
- `JwtSettings:Secret`: Clave firma del token
- `JwtSettings:ExpirationInMinutes`: Expiración del access token (default: 60)
- `ValidIssuer` / `ValidAudience`: `https://localhost:7001`

### Ejecutar el proyecto
```bash
dotnet restore
dotnet run
```

La API estará disponible en `https://localhost:7209` (ver `Properties/launchSettings.json`)

---

## Endpoints de la API

### AuthController (`/api/auth`)

| Endpoint | Método | Auth | Descripción |
|----------|--------|------|-------------|
| `register` | POST | No | Registrar nuevo usuario |
| `login` | POST | No | Iniciar sesión (tokens) |
| `refresh-token` | POST | No | Renovación access token |
| `show_user` | GET | Yes | Información usuario actual |
| `logout` | POST | Yes | Cerrar sesión |
| `change-password` | POST | Yes | Cambiar contraseña |

### CategoriasController (`/api/categorias`)

| Endpoint | Método | Auth | Descripción |
|----------|--------|------|-------------|
| (listado) | GET | No | Listar categorías |

### ProductosController (`/api/productos`)

| Endpoint | Método | Auth | Descripción |
|----------|--------|------|-------------|
| (listado) | GET | Yes | Productos del usuario |
| `{id}` | GET | Yes | Producto por ID |
| (create) | POST | Yes | Crear producto |
| `{id}` | PUT | Yes | Actualizar producto |
| `{id}` | DELETE | Yes | Eliminar producto |

---

## Modelos de Datos Principales

### Usuario
- `id_usuario` (int, PK)
- `Nombre` (string, requerido)
- `Email` (string, único, formato email)
- `PasswordHash` (string, BCrypt hash)
- `Rol` (string, "Usuario" o "Admin", default: "Usuario")
- `IsVerified` (bool, verificación email)
- `IsActive` (bool, estado activo)
- `FechaCreacion` (DateTime)

### Productos
- `id_producto` (int, PK)
- `Nombre` (string, requerido)
- `Precio` (decimal, min 0.01)
- `id_categoria` (int?, FK opcional a Categorias)
- `id_usuario` (int, FK al dueño)
- `FechaCreacion` (DateTime)
- `FechaEdicion` (DateTime?, nullable)

### Categorias
- `id_categoria` (int, PK)
- `nombre` (string, requerido)

### RefreshToken
- `id_token` (int, PK)
- `Token` (string, base64, 64 bytes)
- `FechaExpiracion` (DateTime, 7 días)
- `EsActivo` (calculado: no expirado y no revocado)

---

## Flujo de Autenticación

1. **Registro/Login** → recibe `access_token` + `refresh_token`
2. **Requests subsiguientes** incluyen `Authorization: Bearer {token}` header
3. **Cuando access_token expira** → usa `refresh_token` en `POST /api/auth/refresh-token`
4. **Logout** → revoca todos los refresh tokens del usuario
5. **Middleware** valida estado de cuenta (active/verified) en cada request

---

## Advertencias y Consideraciones

- Swagger/OpenAPI solo habilitado en entorno `Development`
- Todas las operaciones de producto filtran automáticamente por `id_usuario` del token JWT
- Las contraseñas se hash con BCrypt antes de guardarse
- Los tokens tienen expiramiento estricto (`ClockSkew = TimeSpan.Zero`)
- Endpoints públicos deben marcarse con `[AllowAnonymous]` si no requieren auth