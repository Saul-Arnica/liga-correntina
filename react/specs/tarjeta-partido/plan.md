# Plan: Tarjeta de resultado de un partido

**Módulo:** react
**Spec:** `spec.md`

## Archivo de código
- `react/src/components/TarjetaPartido.tsx` (componente + funciones puras)
- Integración mínima en `react/src/App.tsx` y estilos de clase en `react/src/estilos.css` (requerido por `react/README.md` y estándar sin estilos inline)

## Enfoque
- Función pura `obtenerNombreEquipo(id, equipos)` que busca en `equipos` con fallback al `id`.
- Función pura `resolverResultado(partido, nombreLocal, nombreVisitante)` que calcula ganador (`'local' | 'visitante' | null`), texto de marcador (`X - Y` o `Sin jugar`) y etiqueta (`Ganó <equipo>`, `Empate` o `Sin jugar`).
- Componente funcional `TarjetaPartido({ partido, equipos })` con `<article>` semántico, `<header>` para la fecha, `<strong>` + clase `.ganador` para el ganador, marcador y estado.
- En `App.tsx`, mantener `<ListaEquipos />` y agregar `<section>` `Partidos` renderizando `<TarjetaPartido key={partido.id} />`.

## Estándares que aplican
- Español en dominio sin tildes en identificadores; constantes para textos (`TEXTO_SIN_JUGAR`, `TEXTO_EMPATE`).
- Funciones ≤ 20 líneas y ≤ 3 parámetros; anidamiento ≤ 2; componente ≤ 60 líneas y ≤ 5 props; archivo ≤ 150 líneas.
- TypeScript `strict`, `import type`, sin `any`, sin estilos inline, HTML semántico, `key` por `id`, tests por rol/texto (`getByRole`).

## Riesgos y casos borde
- Un solo gol en `null`: tratarlo como `Sin jugar`.
- `id` ausente en `equipos.json`: mostrar el `id` como fallback.
- Mantener `ListaEquipos` intacto para no romper `e2e/inicio.spec.ts`.
