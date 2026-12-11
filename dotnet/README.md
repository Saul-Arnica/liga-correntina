# .NET: resultados y partidos

**Pedido:** "Quiero cargar resultados y consultar los partidos de un equipo."

## Los 2 endpoints

| Endpoint | Para qué |
|---|---|
| `POST /partidos` | Cargar el resultado de un partido |
| `GET /equipos/{id}/partidos` | Ver los partidos de un equipo |

Forma de un partido:

```json
{ "id": 1, "fecha": 1, "local": "camba-cua", "visitante": "river", "golesLocal": 2, "golesVisitante": 1 }
```

Los datos se guardan en memoria.

- Dónde: los dos endpoints en `src/Liga.Api/Program.cs`.
- Ejemplo a seguir: `GET /equipos` y `tests/Liga.Api.Tests/EquiposTests.cs`.
- E2E: un test con `[Trait("Category", "E2E")]`. Una sola prueba: cargar un resultado y verlo al consultar el equipo.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `dotnet run --project src/Liga.Api` (puerto 5080)

## Implementación

- `POST /partidos`: crea un partido en memoria con `id` autogenerado (`201 Created`). Exige `fecha > 0`, dos equipos existentes distintos y goles obligatorios `>= 0`; si falla devuelve `400` con `{"error": "..."}`.
- `GET /equipos/{id}/partidos`: devuelve `200 OK` con todos los partidos del equipo (local o visitante, incluidos sin jugar) ordenados por `fecha` e `id`, o `404` con `{"error": "..."}` si el equipo no existe.
- Tests: `dotnet test --filter "Category!=E2E"` (unitarios) y `dotnet test --filter "Category=E2E"` (E2E).
- Prueba rápida (con la API corriendo en `5080`): `POST http://localhost:5080/partidos` y `GET http://localhost:5080/equipos/camba-cua/partidos`.
