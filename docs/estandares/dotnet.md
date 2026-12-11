# Estándares: dotnet/

Stack: ASP.NET Core 10, xUnit. Además de [general.md](general.md).

## Nombres

| Qué                            | Formato                                    | Ejemplo                      |
| ------------------------------ | ------------------------------------------ | ---------------------------- |
| Clases, records, métodos       | `PascalCase`                               | `CalculadoraTabla`           |
| Archivo                        | un tipo público = un archivo, mismo nombre | `Equipo.cs`                  |
| Variables locales y parámetros | `camelCase`                                | `golesLocal`                 |
| Campos privados                | `_camelCase`                               | `_equipos`                   |
| Interfaces                     | `IPascalCase`                              | `IRepositorioEquipos`        |
| Constantes                     | `PascalCase`                               | `MaxEquipos`                 |
| Métodos async                  | sufijo `Async`                             | `ObtenerEquiposAsync`        |
| Tests (clase)                  | `<Tema>Tests`                              | `EquiposTests`               |
| Tests (método)                 | `Frase_con_guiones_bajos` con ID           | `CA1_devuelve_los_8_equipos` |
| Rutas                          | plural, minúscula                          | `/equipos`                   |

## Arquitectura

```
src/Liga.Api/
  Program.cs        arranque y registro de endpoints
  Modelos/          records de dominio (Equipo, Partido)
  Endpoints/        un archivo por recurso: `EquiposEndpoints.cs`
tests/Liga.Api.Tests/
```

- Minimal API. Cada recurso expone `MapEquipos(this WebApplication app)`.
- `Program.cs` solo arma y registra; no tiene lógica.
- Modelos como `record` inmutables.
- Nullable activo: `int?` para goles de partidos sin jugar, nunca `-1`.
- Sin dependencias NuGet nuevas.
-  Errores '400' y '404' devuelven siempre JSON '{"error": "el error en español"}'

## Límites propios

- Endpoint (lambda o método): máximo 15 líneas.
- Clase: máximo 120 líneas.

## Tests

- xUnit + `WebApplicationFactory<Program>`.
- E2E marcado `[Trait("Category", "E2E")]`.
- Comandos: `dotnet test --filter "Category!=E2E"` y `dotnet test --filter "Category=E2E"`.
