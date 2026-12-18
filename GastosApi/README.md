# GastosApi

API REST en C# / .NET 10 para registrar gastos (combustible, peajes, mantenimiento...).
Proyecto de práctica para repasar ASP.NET Core minimal APIs y pruebas automáticas.

## Qué hace

- Lista, consulta, crea, actualiza y borra gastos (CRUD).
- Valida que el monto sea mayor que cero y que la categoría no esté vacía.
- Devuelve los códigos HTTP correctos: 200, 201, 204, 400 y 404.
- Documentación OpenAPI en `/openapi/v1.json`.

## Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/gastos` | Lista todos los gastos |
| GET | `/gastos/{id}` | Consulta un gasto |
| POST | `/gastos` | Crea un gasto |
| PUT | `/gastos/{id}` | Actualiza un gasto |
| DELETE | `/gastos/{id}` | Borra un gasto |

## Cómo ejecutarla

```
dotnet run --project GastosApi
```

La consola muestra la dirección en la que escucha. Puedes probarla con
`GastosApi/pruebas.http` desde Visual Studio.

Los datos viven en memoria: al reiniciar la API vuelven a los 5 gastos iniciales.

## Pruebas

```
dotnet test
```

Incluye pruebas unitarias del validador y pruebas de integración de la API (xUnit).

## Tecnologías

C#, .NET 10, ASP.NET Core minimal API, xUnit, OpenAPI.