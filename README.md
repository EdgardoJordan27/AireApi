# AireApi

API REST que recibe lecturas de sensores de calidad del aire en una planta industrial y genera alertas cuando los contaminantes pasan de ciertos límites.

Es un proyecto académico de la carrera de Desarrollo de Software en la UEES.

## Cómo funciona

1. Un sensor envía sus valores de PM2.5, PM10 y CO2.
2. La API rechaza los valores negativos y guarda la lectura.
3. Si algún valor pasa del límite, se registra una alerta leve, moderada, crítica o extrema.
4. Las lecturas se pueden consultar junto con la temperatura y la humedad actuales, que se obtienen de Open-Meteo.

## Endpoints

| Método | Ruta | Descripción |
| --- | --- | --- |
| POST | `/api/auth/login` | Devuelve el token de acceso |
| POST | `/api/lecturas` | Registra una lectura |
| GET | `/api/lecturas` | Consulta con filtros por sensor, fechas y contaminante |
| GET | `/api/lecturas/{id}/enriquecida` | Lectura con datos del clima |
| GET | `/api/alertas/sensor/{sensorId}` | Alertas de un sensor |

Todos requieren un token JWT, excepto el inicio de sesión.

## Tecnologías

- .NET 10 y ASP.NET Core Web API
- Entity Framework Core y MySQL 8
- JWT y Swagger

## Estructura

```
src/
  AireApi.Domain/          Entidades
  AireApi.Application/     Servicios, interfaces y DTO
  AireApi.Infrastructure/  Base de datos, repositorios y servicio del clima
  AireApi.API/             Controladores, middleware y configuración
database/
  schema.sql               Tablas y sensores de ejemplo
```

## Cómo ejecutarlo

Requiere el SDK de .NET 10 y MySQL 8.

1. Clonar el repositorio y crear la base de datos:

   ```bash
   git clone https://github.com/EdgardoJordan27/AireApi.git
   cd AireApi
   mysql -u root -p < database/schema.sql
   ```

2. Configurar las claves fuera del código:

   ```bash
   cd src/AireApi.API
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=aire_db;User=root;Password=TU_PASSWORD;"
   dotnet user-secrets set "Jwt:Key" "una-clave-propia-de-al-menos-32-caracteres"
   ```

3. Iniciar la API con `dotnet run` y abrir `http://localhost:49713/swagger`.

## Limitaciones

Los usuarios de demostración están escritos en `AuthController.cs`. En un sistema real irían en la base de datos con la contraseña cifrada.
