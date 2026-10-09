# Frankfurter Proxy API

API REST en ASP.NET Core .NET 8 que consulta tasas de cambio de [Frankfurter](https://www.frankfurter.app/), las persiste en SQL Server mediante Entity Framework Core y ofrece operaciones de consulta, administración y análisis.

## Funcionalidad

- Consulta y sincronización de monedas y tasas recientes, históricas y por período.
- Persistencia de divisas y tasas con Entity Framework Core.
- Endpoints de CRUD de tasas, protegidos con JWT para operaciones de escritura.
- Conversión de divisas, cálculo de promedio y consulta de mínimos y máximos.
- Swagger para explorar los endpoints en desarrollo.

## Tecnologías

- ASP.NET Core Web API, .NET 8
- Entity Framework Core y SQL Server
- JWT Bearer
- Swagger / Swashbuckle

## Requisitos

- SDK y runtime de ASP.NET Core .NET 8.
- SQL Server disponible localmente o en red.
- Acceso a Internet para consultar Frankfurter.

## Configuración

La cadena de conexión se configura en `appsettings.json`, bajo `ConnectionStrings:DefaultConnection`. El valor de desarrollo actual apunta a `localhost` y a la base `FrankfurterDb`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FrankfurterDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Ajusta el servidor, la instancia o el mecanismo de autenticación para tu entorno. No guardes contraseñas ni claves JWT de producción en el repositorio; utiliza User Secrets o variables de entorno.

## Ejecución local

Con SQL Server disponible y la cadena de conexión configurada, ejecuta la API desde la carpeta del proyecto:

```powershell
dotnet run --launch-profile http
```

La API queda disponible en `http://localhost:5099`; en desarrollo, Swagger está en [http://localhost:5099/swagger](http://localhost:5099/swagger). Al iniciar, la aplicación aplica las migraciones de Entity Framework a la base configurada.

## Base de datos

Entity Framework administra el esquema mediante las migraciones del directorio [Migrations](Migrations/). La base contiene:

- `Currencies`: códigos y nombres de las monedas.
- `ExchangeRates`: moneda base, moneda objetivo, tasa y fecha, con referencias a `Currencies`.

El archivo [database/FrankfurterDb.sql](database/FrankfurterDb.sql) es un script auxiliar de inicialización y datos de demostración. **Es destructivo si se ejecuta en una base que ya contiene esas tablas**: elimina `ExchangeRates` y `Currencies` antes de crearlas. No lo ejecutes sobre una base con datos que quieras conservar. Para la configuración normal, inicia la aplicación y deja que EF Core aplique las migraciones.

## Autenticación

Solicita un JWT en:

```http
POST /api/Auth/login
Content-Type: application/json
```

```json
{
  "username": "admin",
  "password": "Admin123!"
}
```

Las credenciales que contiene actualmente `AuthController` son fijas para demostración. No son adecuadas para producción: deben sustituirse por un mecanismo de identidad y almacenamiento seguro de contraseñas. Envía el token en las operaciones protegidas con:

```http
Authorization: Bearer <token>
```

## Endpoints

Los endpoints usan el prefijo `/api`. Las operaciones marcadas con JWT requieren autenticación.

| Método | Ruta | Uso | JWT |
|---|---|---|---|
| `POST` | `/api/Auth/login` | Obtener token | No |
| `POST` | `/api/Rates/sync/currencies` | Sincronizar monedas | Sí |
| `POST` | `/api/Rates/sync/latest?baseCurrency=EUR` | Consultar y guardar tasas recientes | Sí |
| `POST` | `/api/Rates/sync/historical?date=2024-01-01&baseCurrency=EUR` | Consultar y guardar tasas de una fecha | Sí |
| `POST` | `/api/Rates/sync/timeseries?startDate=2024-01-01&endDate=2024-01-07&baseCurrency=EUR` | Consultar y guardar una serie temporal | Sí |
| `GET` | `/api/Rates` | Listar tasas almacenadas | No |
| `GET` | `/api/Rates/{id}` | Obtener una tasa por ID | No |
| `GET` | `/api/Rates/currency/{baseCurrency}` | Filtrar por moneda base | No |
| `POST` | `/api/Rates` | Crear una tasa | Sí |
| `PUT` | `/api/Rates/{id}` | Actualizar tasa y fecha | Sí |
| `DELETE` | `/api/Rates/{id}` | Eliminar una tasa | Sí |
| `PUT` | `/api/Rates/currency/{baseCurrency}` | Actualizar tasas de una moneda base | Sí |
| `DELETE` | `/api/Rates/currency/{baseCurrency}` | Eliminar en bloque tasas por moneda base | Sí |
| `GET` | `/api/Rates/convert?from=USD&to=EUR&amount=100` | Convertir una cantidad; acepta `date` opcional | No |
| `GET` | `/api/Rates/average?baseCurrency=EUR&targetCurrency=USD&start=2024-01-01&end=2024-01-07` | Calcular tasa promedio almacenada | No |
| `GET` | `/api/Rates/minmax?baseCurrency=EUR&targetCurrency=USD&start=2024-01-01&end=2024-01-07` | Obtener tasas mínima y máxima almacenadas | No |

## Postman

Importa la colección [postman/FrankfurterProxyApi.postman_collection.json](postman/FrankfurterProxyApi.postman_collection.json). Su variable `baseUrl` está configurada como `http://localhost:5099`; ejecuta primero el login para guardar el token. La guía de uso está en [postman/README.md](postman/README.md).

Las solicitudes de eliminación son destructivas. Deja la eliminación por moneda base para el final de las pruebas.

## Evidencias

El documento con las capturas verificadas de instalación, SQL Server, ejecución, autenticación, sincronización, consultas, CRUD y análisis está en [docs/evidencias.md](docs/evidencias.md). Las imágenes están en [docs/imagenes](docs/imagenes/).

**Seguridad:** la captura de login incluida en las evidencias muestra parte del JWT. Verifica que el token no siga siendo válido y redacta su valor antes de distribuir el documento.

## Estructura

- `Controllers/`: controladores REST y autenticación.
- `Data/`: contexto de Entity Framework Core.
- `Models/`: entidades y DTOs.
- `Services/`: integración con Frankfurter.
- `Migrations/`: migraciones de base de datos.
- `database/`: script SQL auxiliar.
- `postman/`: colección y guía de pruebas.
- `docs/`: documentación y capturas de evidencias.
