# Plan: Resultados y partidos

**Módulo:** `dotnet`
**Spec:** `spec.md`

## Archivo de código
Ruta del único archivo de código que se toca (siguiendo `dotnet/README.md` y la regla de 1 archivo por tarea de `AGENTS.md`):

- `dotnet/src/Liga.Api/Program.cs`

Archivo de tests nuevo:
- `dotnet/tests/Liga.Api.Tests/PartidosTests.cs`

## Enfoque
- Definir el record inmutable `NuevoPartido(int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante)` y constantes con los mensajes de error en español.
- Extraer validación de `NuevoPartido` y creación/consulta sobre `partidos` en funciones pequeñas con nombre claro (`ValidarNuevoPartido`, `ExisteEquipo`, `CrearPartido`, `ObtenerPartidosDeEquipo`).
- Registrar `POST /partidos` (devuelve `400` con `{"error": "..."}` o `201 Created` con el partido creado) y `GET /equipos/{id}/partidos` (devuelve `404` con `{"error": "..."}` o `200 OK` con partidos ordenados por `fecha` e `id`).
- Aislar cada test en `PartidosTests` con su propia instancia de `WebApplicationFactory<Program>` para que el estado en memoria no se filtre entre tests.

## Estándares que aplican
- `general.md`: dominio en español sin tildes en identificadores, funciones `<= 20` líneas, `<= 3` parámetros, `<= 2` niveles de anidamiento, archivo de código `<= 150` líneas, archivo de test `<= 200` líneas, sin textos mágicos, booleanos con `es`/`tiene`/`hay`, tests independientes sin lógica interna.
- `dotnet.md`: Minimal API, `record` inmutables, `int?` para goles sin jugar, sin dependencias NuGet nuevas, endpoints `<= 15` líneas, errores `400` y `404` siempre con JSON `{"error": "..."}` en español, métodos de test `CA1_...` / `HU1_...` y `[Trait("Category", "E2E")]` para E2E.
- Nota de alcance: `dotnet.md` menciona `Endpoints/` para apps más grandes, pero `dotnet/README.md` y `AGENTS.md` indican mantener los dos endpoints en `Program.cs` (un solo archivo de código, sin refactors ni capas).

## Riesgos y casos borde
- Estado compartido en memoria entre tests: se mitiga creando un `WebApplicationFactory<Program>` nuevo por test en `PartidosTests`.
- Goles nulos, goles negativos, `fecha <= 0`, equipo vacío/inexistente o `local == visitante` en `POST /partidos`: cubiertos en `ValidarNuevoPartido` y validados en `CA-2`.
- Partidos de fecha 3 sin jugar (`golesLocal: null`, `golesVisitante: null`): deben seguir apareciendo en `GET /equipos/{id}/partidos`.
