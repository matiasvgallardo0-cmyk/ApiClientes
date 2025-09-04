# ClientesApi (.NET 8 Web API)

- `GET /api/clientes/sp?page=1&pageSize=10`  → Stored Procedure
- `GET /api/clientes/linq?page=1&pageSize=10` → EF Core (LINQ)

## BD
Ejecuta `ClientesApi/Scripts/create_database.sql` en SQL Server.

## Ejecutar
```bash
dotnet restore
dotnet run --project ClientesApi/ClientesApi.csproj
```
Swagger: `http://localhost:5198/swagger`