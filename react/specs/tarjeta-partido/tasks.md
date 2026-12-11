# Tareas: Tarjeta de resultado de un partido

**Módulo:** react
**Plan:** `plan.md`

Marcá `[x]` al terminar cada una. Orden fijo: rojo, verde, prueba humana, E2E, cierre.
Los unitarios se escriben **antes** del código (T1). Los E2E se escriben **después** del OK de la persona (T4), nunca antes.

- [x] T1 **Rojo** (testeador): un test por criterio (CA-1…CA-4) en `src/components/TarjetaPartido.test.tsx`. Correr `npm test`: deben fallar por falta de funcionalidad.
- [x] T2 **Verde** (codeador): código mínimo en `src/components/TarjetaPartido.tsx`, integración en `src/App.tsx` y clases en `src/estilos.css`. Correr `npm test`: pasan. Indicar cómo probarlo a mano (<5 líneas).
- [x] T3 **Prueba humana** (persona): prueba a mano con `npm run dev` y da el OK. **PARAR hasta el OK.**
- [x] T4 **E2E** (testeador): una prueba por historia (HU-1, HU-2) en `e2e/partidos.spec.ts`. Correr `npm run e2e`: pasan.
- [x] T5 **Cierre y documentación** (codeador): documentar en `react/README.md` qué hace lo nuevo y cómo probarlo, pasar `spec.md` a `implementada`, y dar resumen final (<8 líneas).
