# SQL Server setup

1. Abre SQL Server Management Studio o Azure Data Studio.
2. Ejecuta el script [FrankfurterDb.sql](FrankfurterDb.sql).
3. Verifica que se crea la base `FrankfurterDb`.
4. Asegúrate de que la cadena de conexión en [appsettings.json](../appsettings.json) coincida con tu servidor local.

Ejemplo de conexión local:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=FrankfurterDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Si usas SQL Server con autenticación por usuario y contraseña, usa:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=FrankfurterDb;User Id=tu_usuario;Password=tu_password;TrustServerCertificate=True;"
}
```
