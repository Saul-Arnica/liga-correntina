# React: tarjeta de resultado

**Pedido:** "Quiero ver cada partido en una tarjeta, y que se note quién ganó."

- Datos: `src/data/partidos.json` y `src/data/equipos.json`.
- Dónde: un componente nuevo `src/components/TarjetaPartido.tsx`, mostrado en `src/App.tsx`.
- Ejemplo a seguir: `src/components/ListaEquipos.tsx` y su test.
- E2E: en `e2e/`.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `npm run dev`

## Implementación

- `src/components/TarjetaPartido.tsx` muestra cada partido en un `<article>` con fecha, equipos resueltos desde `equipos.json` (con fallback al `id`), marcador y estado (`Ganó <equipo>` en verde, `Empate` en amarillo o `Sin jugar` cuando faltan goles).
- `src/App.tsx` lista las tarjetas debajo de `ListaEquipos` en la sección **Partidos**.
- Tests unitarios: `npm test` (`src/components/TarjetaPartido.test.tsx`).
- Tests E2E: `npm run e2e` (`e2e/partidos.spec.ts`).
