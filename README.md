# API Calidad del Aire

API RESTful para la gestion de sensores de calidad del aire en planta industrial. Construida con .NET 10, Clean Architecture y MySQL.

## Requisitos

- .NET 10 SDK
- MySQL 8.x
- Git

## Configuracion

1. Clonar el repositorio:
   ```
   git clone <url-repositorio>
   cd AireApi
   ```

2. Crear la base de datos ejecutando el script:
   ```
   mysql -u root -p < database/schema.sql
   ```

3. Actualizar la cadena de conexion en `src/AireApi.API/appsettings.json`:
   ```json
   "DefaultConnection": "Server=localhost;Database=aire_db;User=root;Password=TU_PASSWORD;"
   ```

4. Restaurar paquetes y ejecutar:
   ```
   cd src/AireApi.API
   dotnet restore
   dotnet run
   ```

5. Acceder a Swagger: `http://localhost:5000/swagger`

## Autenticacion

Realizar POST a `/api/auth/login` con:
```json
{ "usuario": "admin", "password": "Admin123!" }
```

Copiar el token y usarlo en Swagger con el formato: `Bearer <token>`

## Estructura

```
src/
  AireApi.Domain/          Entidades del dominio
  AireApi.Application/     Servicios, interfaces y DTOs
  AireApi.Infrastructure/  Repositorios, DbContext y servicios externos
  AireApi.API/             Controllers, middleware y configuracion
database/
  schema.sql               Script de creacion de tablas
```

## Credenciales de prueba

| Usuario | Password    | Rol           |
|---------|-------------|---------------|
| admin   | Admin123!   | Administrador |
| sensor  | Sensor123!  | Operador      |
