# Evidencias de Frankfurter Proxy API

**Proyecto:** Frankfurter Proxy API  
**Tecnología:** ASP.NET Core .NET 8, Entity Framework Core y SQL Server  


## 1. Objetivo

Este documento reúne evidencias visuales de la configuración, ejecución y pruebas funcionales de Frankfurter Proxy API.

## 2. Evidencias

### Evidencia 1. Entorno y versión de .NET

**Descripción:** SDK y runtimes .NET 8 instalados.

**Archivo:** `docs/imagenes/evidencia-01-entorno-dotnet8.png`

![SDK y runtimes .NET 8](imagenes/evidencia-01-entorno-dotnet8.png)

### Evidencia 2. Base de datos

**Descripción:** SSMS muestra `FrankfurterDb`, las tablas `Currencies` y `ExchangeRates`, y filas guardadas.

**Archivo:** `docs/imagenes/evidencia-02-sqlserver-migraciones.png`

![Tablas y datos de FrankfurterDb en SSMS](imagenes/evidencia-02-sqlserver-migraciones.png)

### Evidencia 3. API en ejecución

**Descripción:** La terminal confirma que la API inició en `http://localhost:5099` y que el entorno es `Development`. La captura también muestra un aviso de redirección HTTPS sin puerto configurado.

**Archivo:** `docs/imagenes/evidencia-03-api-en-ejecucion.png`

![API ejecutándose en localhost:5099](imagenes/evidencia-03-api-en-ejecucion.png)

### Evidencia 4. Autenticación JWT

**Descripción:** En Postman se ejecutó `POST /api/Auth/login`. La respuesta fue `200 OK` y devolvió un token JWT con su fecha de expiración. La colección aparece con el nombre «API Proxy de Tasas de Cambio - Frankfurter».

**Archivo:** `docs/imagenes/evidencia-04-login-jwt.png`

![Respuesta de login JWT en Postman](imagenes/evidencia-04-login-jwt.png)


### Evidencia 5. Sincronización de monedas

**Descripción:** En Postman se ejecutó `POST /api/Rates/sync/currencies`. La API respondió `200 OK` con el mensaje `Monedas sincronizadas correctamente.`. La solicitud aparece en la colección «API Proxy de Tasas de Cambio - Frankfurter».

**Archivo:** `docs/imagenes/evidencia-05-sincronizacion-monedas.png`

![Respuesta exitosa de sincronización de monedas en Postman](imagenes/evidencia-05-sincronizacion-monedas.png)

### Evidencia 6. Consulta de tasas

**Descripción:** Consulta de tasas guardadas mediante los endpoints de lectura.

**Archivo:** `docs/imagenes/evidencia-06-consulta-de-tasas.png`

![Respuesta de consulta de tasas en Postman](imagenes/evidencia-06-consulta-de-tasas.png)

**Nota:** La captura muestra el cuerpo con tasas devueltas por `GET /api/Rates`.

### Evidencia 7. Operaciones CRUD

**Descripción:** Pruebas de creación, actualización y eliminación de registros usando autorización JWT.

**Archivos:** `docs/imagenes/evidencia-07a-crear-tasa.png`, `docs/imagenes/evidencia-07b-actualizar-tasa.png` y `docs/imagenes/evidencia-07c-eliminar-tasa.png`.

**Resultado:** La creación devolvió la tasa con ID `217`. La actualización y eliminación de ese registro respondieron `204 No Content`, que indica éxito sin cuerpo de respuesta.

![Creación de una tasa con ID 217](imagenes/evidencia-07a-crear-tasa.png)

![Actualización de la tasa 217 con respuesta 204](imagenes/evidencia-07b-actualizar-tasa.png)

![Eliminación de la tasa 217 con respuesta 204](imagenes/evidencia-07c-eliminar-tasa.png)

**Nota:** Las capturas prueban alta, actualización y eliminación por ID. 

### Evidencia 8. Sincronización histórica y serie temporal

**Descripción:** Postman muestra la respuesta de sincronización histórica (`04`) y de la serie temporal (`05`), ambas con mensaje de almacenamiento exitoso.

**Archivos:** `docs/imagenes/evidencia-09a-sincronizacion-historica.png` y `docs/imagenes/evidencia-09b-serie-temporal.png`.

![Sincronización de tasas históricas](imagenes/evidencia-09a-sincronizacion-historica.png)

![Sincronización de serie temporal](imagenes/evidencia-09b-serie-temporal.png)


### Evidencia 9. Sincronización de tasas recientes

**Descripción:** Postman muestra el mensaje `Tasas recientes almacenadas exitosamente.` para `03 - Sincronizar tasas recientes`.

**Archivo:** `docs/imagenes/evidencia-10-sincronizacion-recientes.png`

![Sincronización de tasas recientes](imagenes/evidencia-10-sincronizacion-recientes.png)


### Evidencia 10. Conversión y análisis

**Archivos:** `docs/imagenes/evidencia-10a-conversion.png`, `docs/imagenes/evidencia-10b-promedio.png` y `docs/imagenes/evidencia-10c-minmax.png`.

![Conversión de 100 USD a EUR](imagenes/evidencia-10a-conversion.png)

![Tasa promedio EUR a USD](imagenes/evidencia-10b-promedio.png)

![Tasas mínima y máxima EUR a USD](imagenes/evidencia-10c-minmax.png)

**Resultado:** Se muestran las respuestas de conversión, promedio y mínimo/máximo para el rango indicado. 

