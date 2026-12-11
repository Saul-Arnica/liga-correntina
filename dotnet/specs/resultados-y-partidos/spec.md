# Resultados y partidos

**Módulo:** `dotnet`
**Estado:** implementada

## Problema
La API de `dotnet/` solo expone `GET /equipos`. Falta cargar el resultado de un partido en memoria y consultar todos los partidos de un equipo.

## Decisiones
- `POST /partidos` crea un partido nuevo en memoria con `id` autogenerado (`max + 1`) y devuelve `201 Created` con el partido creado.
- `POST /partidos` exige `fecha > 0`, `local` y `visitante` existentes entre los 8 equipos, `local != visitante`, y `golesLocal`/`golesVisitante` no nulos y `>= 0`; si algo falla devuelve `400` con `{"error": "..."}`.
- `GET /equipos/{id}/partidos` devuelve `200` con todos los partidos del equipo (local o visitante, incluidos los sin jugar con goles `null`), ordenados por `fecha` ascendente y luego `id` ascendente.
- Si `{id}` no existe entre los 8 equipos, `GET /equipos/{id}/partidos` devuelve `404` con `{"error": "..."}`.
- Todos los errores `400` y `404` devuelven JSON `{"error": "mensaje en español"}` según `docs/estandares/dotnet.md`.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | operador de la liga | cargar el resultado de un partido por `POST /partidos` | registrar resultados en memoria |
| HU-2 | aficionado | consultar los partidos de un equipo por `GET /equipos/{id}/partidos` | ver los resultados y próximos partidos ordenados |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | datos válidos (`fecha > 0`, dos equipos distintos existentes, goles `>= 0`) | envío `POST /partidos` | devuelve `201 Created` con el partido creado y un `id` nuevo |
| CA-2 | HU-1 | datos inválidos (equipo inexistente, mismo equipo, `fecha <= 0` o goles nulos/negativos) | envío `POST /partidos` | devuelve `400 Bad Request` con `{"error": "..."}` en español sin guardar el partido |
| CA-3 | HU-2 | un equipo existente (ej. `camba-cua`) | consulto `GET /equipos/{id}/partidos` | devuelve `200 OK` con sus partidos de local y visitante (incluidos sin jugar) ordenados por `fecha` e `id` |
| CA-4 | HU-2 | un equipo inexistente (ej. `inexistente`) | consulto `GET /equipos/{id}/partidos` | devuelve `404 Not Found` con `{"error": "..."}` en español |

## Fuera de alcance
- Editar o borrar partidos existentes.
- Tabla de posiciones y estadísticas.
- Persistencia en base de datos y autenticación.
