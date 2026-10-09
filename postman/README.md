# Colección Postman - API Proxy de Tasas de Cambio

## 1. Abrir la colección

Importa el archivo `FrankfurterProxyApi.postman_collection.json` en Postman.

## 2. Orden recomendado de ejecución

Las solicitudes aparecen numeradas en la colección. Sigue el orden desde el inicio:

1. `01 - Iniciar sesión y obtener token`
2. `02 - Sincronizar monedas`
3. `03 - Sincronizar tasas recientes`
4. Ejecuta las sincronizaciones histórica y de serie temporal si necesitas esos datos.
5. Ejecuta las consultas y análisis.
6. Prueba las operaciones CRUD.
7. Deja las solicitudes de eliminación para el final. La última elimina todas las tasas cuya moneda base sea EUR.

Credenciales:

- username: `admin`
- password: `Admin123!`

La colección guarda el token JWT en la variable `token` automáticamente.

## 3. Usar endpoints protegidos

Las peticiones con autorización usan:

```http
Authorization: Bearer {{token}}
```

## 4. URL base

La variable base es:

```text
http://localhost:5099
```

## 5. Endpoints principales

- `POST /api/Auth/login`
- `POST /api/Rates/sync/currencies`
- `POST /api/Rates/sync/latest?baseCurrency=EUR`
- `POST /api/Rates/sync/historical?date=2024-01-01&baseCurrency=EUR`
- `POST /api/Rates/sync/timeseries?startDate=2024-01-01&endDate=2024-01-07&baseCurrency=EUR`
- `GET /api/Rates`
- `GET /api/Rates/{id}`
- `GET /api/Rates/currency/{baseCurrency}`
- `GET /api/Rates/average?baseCurrency=EUR&targetCurrency=USD&start=2024-01-01&end=2024-01-07`
- `GET /api/Rates/minmax?baseCurrency=EUR&targetCurrency=USD&start=2024-01-01&end=2024-01-07`
- `GET /api/Rates/convert?from=USD&to=EUR&amount=100&date=2024-01-01`
- `POST /api/Rates`
- `PUT /api/Rates/{id}`
- `DELETE /api/Rates/{id}`
- `PUT /api/Rates/currency/{baseCurrency}`
- `DELETE /api/Rates/currency/{baseCurrency}`

## 6. Importante

Si la API no responde, verifica que esté corriendo en el puerto 5099:

```powershell
cd "c:\Users\SOCIUS S540\FrankfurterProxyApi"
dotnet run
```

También debes tener SQL Server disponible para que Entity Framework haga persistencia.
