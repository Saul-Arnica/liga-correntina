# Tarjeta de resultado de un partido

**Módulo:** react
**Estado:** implementada

## Problema
Mostrar cada partido de la Liga Correntina en una tarjeta legible donde se distinga quién ganó, si empataron o si todavía no se jugó.

## Decisiones
- Ganador resaltado en negrita y etiqueta `Ganó <equipo>` destacada en verde mediante clase CSS.
- Empate sin equipo resaltado y con etiqueta `Empate` destacada en amarillo mediante clase CSS.
- Si uno o ambos goles son `null`, mostrar `Sin jugar` sin marcador ni ganador.
- Resolver nombres desde `equipos.json` con fallback al `id` si no existe.
- Cada tarjeta es un `<article>` con `Fecha N`, local, marcador (`X - Y`) y visitante.
- Listar todos los partidos en orden en una sección `Partidos` debajo de `Equipos` en `App.tsx`.

## Historias de usuario
| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | Hincha | Ver los partidos jugados en tarjetas donde se distinga ganador o empate | Conocer los resultados de un vistazo |
| HU-2 | Hincha | Ver los partidos pendientes con texto explícito en español | Saber qué partidos todavía no se jugaron |

## Criterios de aceptación
| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | Un partido jugado donde gana el local | Se renderiza la tarjeta | Muestra `Fecha N`, ambos equipos, marcador `X - Y` y `Ganó <local>` |
| CA-2 | HU-1 | Un partido jugado donde gana el visitante | Se renderiza la tarjeta | Muestra marcador `X - Y` y `Ganó <visitante>` |
| CA-3 | HU-1 | Un partido jugado empatado | Se renderiza la tarjeta | Muestra marcador `X - Y` y `Empate`, sin texto de ganador |
| CA-4 | HU-2 | Un partido con uno o ambos goles en `null` | Se renderiza la tarjeta | Muestra `Sin jugar` en lugar del marcador, sin `null` ni ganador |

## Fuera de alcance
- Filtros o agrupación por fecha/equipo.
- Carga o edición de resultados y tabla de posiciones.
