# BancoGuayaquil Movements API

Backend REST en ASP.NET Core para consultar movimientos de cuenta de una app iOS. La solucion usa arquitectura por capas, Entity Framework Core, Swagger, seed automatico de 1.500 movimientos.

## Requisitos previos

- Visual Studio 2022.
- .NET 8 SDK.
- Acceso a NuGet para restaurar paquetes.

## Ejecutar el API

Desde la raiz del repositorio:

```powershell
dotnet restore
dotnet build
dotnet run --project src/BancoGuayaquil.Movements.Api/BancoGuayaquil.Movements.Api.csproj
```

La API queda disponible por defecto en:

- `http://localhost:5217`
- `https://localhost:7217`

Swagger se abre en:

- `http://localhost:5217/swagger`
- `https://localhost:7217/swagger`

## Endpoints

### GET `/api/movements`

Query params:

- `page`: pagina actual. Por defecto `1`.
- `pageSize`: registros por pagina. Por defecto `30`, maximo `100`.
- `fromDate`: fecha inicial opcional en formato `yyyy-MM-dd`.
- `toDate`: fecha final opcional en formato `yyyy-MM-dd`.
- `search`: texto opcional para buscar por `personName`, `description` o `reference`.
- `sort`: solo se soporta `date_desc`.

Ejemplo:

```http
GET /api/movements?page=1&pageSize=30&fromDate=2026-04-01&toDate=2026-06-15&search=Maria&sort=date_desc
```

### GET `/api/movements/{id}`

Retorna el detalle completo del movimiento. Si no existe retorna `404`.

## Formato de respuesta

```json
{
  "message": null,
  "data": {},
  "error": null
}
```

En listados, `data` contiene:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 30,
  "totalItems": 1500,
  "totalPages": 50,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

## Arquitectura

- `Domain`: entidades y enums puros del negocio.
- `Infrastructure`: `AppDbContext`, seed y repositorio EF Core.
- `Application`: DTOs, interfaces, mapeos, reglas de validacion y servicios.
- `Api`: controllers, Swagger, CORS, middleware global de errores y configuracion.
- `Tests`: pruebas unitarias de servicio y controller.

El controller no expone entidades de EF ni contiene logica de negocio. La consulta vive en `MovementService` y el acceso a datos en `MovementRepository`.

## Base de datos y seed

Por defecto se usa EF Core InMemory, al iniciar la app se ejecuta `DataSeeder` y crea 1.500 movimientos si la base esta vacia.

Los datos tienen:

- Fechas distribuidas dentro de los ultimos 90 dias, aproximando 3 meses.
- Referencias unicas.
- Montos positivos y negativos.
- Estados `Cobrado`, `Pendiente`, `Reversado`.
- Tipos `Debit`, `Credit`, `Transfer`.
- Canales `Mobile`, `Web`, `ATM`, `Branch`.

## Escalar de 1.500 a 50.000 movimientos

Para 50.000 movimientos conviene cambiar InMemory a SQLite o SQL Server/PostgreSQL, mantener indices sobre `TransactionDate`, `Reference` y campos de busqueda, y evitar traer datos completos antes de paginar. El repositorio ya pagina en base de datos con `Skip` y `Take`.

Para busquedas mas exigentes se puede agregar una columna normalizada o full-text search. Para alto trafico, agrega cache por filtros frecuentes, `AsNoTracking` como ya esta aplicado, observabilidad, limites de `pageSize`, y eventualmente paginacion por cursor si el scroll infinito necesita estabilidad perfecta mientras entran nuevas transacciones.