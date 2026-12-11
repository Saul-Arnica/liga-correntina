import type { Equipo, Partido } from '../types'

const TEXTO_SIN_JUGAR = 'Sin jugar'
const TEXTO_EMPATE = 'Empate'
const PREFIJO_GANADOR = 'Ganó'
const PREFIJO_FECHA = 'Fecha'
const CLASE_ESTADO_GANADOR = 'tarjeta-estado estado-ganador'
const CLASE_ESTADO_EMPATE = 'tarjeta-estado estado-empate'

type Ganador = 'local' | 'visitante' | null

type ResultadoPartido = {
  ganador: Ganador
  marcador: string
  etiqueta: string | null
}

type TarjetaPartidoProps = {
  partido: Partido
  equipos: Equipo[]
}

export function obtenerNombreEquipo(id: string, equipos: Equipo[]): string {
  const equipo = equipos.find((item) => item.id === id)
  return equipo ? equipo.nombre : id
}

export function resolverResultado(
  partido: Partido,
  nombreLocal: string,
  nombreVisitante: string,
): ResultadoPartido {
  const { golesLocal, golesVisitante } = partido
  if (golesLocal === null || golesVisitante === null) {
    return { ganador: null, marcador: TEXTO_SIN_JUGAR, etiqueta: null }
  }
  const marcador = `${golesLocal} - ${golesVisitante}`
  if (golesLocal > golesVisitante) {
    return { ganador: 'local', marcador, etiqueta: `${PREFIJO_GANADOR} ${nombreLocal}` }
  }
  if (golesVisitante > golesLocal) {
    return { ganador: 'visitante', marcador, etiqueta: `${PREFIJO_GANADOR} ${nombreVisitante}` }
  }
  return { ganador: null, marcador, etiqueta: TEXTO_EMPATE }
}

export function TarjetaPartido({ partido, equipos }: TarjetaPartidoProps) {
  const nombreLocal = obtenerNombreEquipo(partido.local, equipos)
  const nombreVisitante = obtenerNombreEquipo(partido.visitante, equipos)
  const resultado = resolverResultado(partido, nombreLocal, nombreVisitante)
  const esGanadorLocal = resultado.ganador === 'local'
  const esGanadorVisitante = resultado.ganador === 'visitante'
  const tieneGanador = resultado.ganador !== null
  const claseEstado = tieneGanador ? CLASE_ESTADO_GANADOR : CLASE_ESTADO_EMPATE

  return (
    <article
      className="tarjeta-partido"
      aria-label={`${PREFIJO_FECHA} ${partido.fecha}: ${nombreLocal} contra ${nombreVisitante}`}
    >
      <header className="tarjeta-fecha">
        {PREFIJO_FECHA} {partido.fecha}
      </header>
      <p className="tarjeta-marcador">
        {esGanadorLocal ? (
          <strong className="equipo ganador">{nombreLocal}</strong>
        ) : (
          <span className="equipo">{nombreLocal}</span>
        )}
        <span className="marcador">{resultado.marcador}</span>
        {esGanadorVisitante ? (
          <strong className="equipo ganador">{nombreVisitante}</strong>
        ) : (
          <span className="equipo">{nombreVisitante}</span>
        )}
      </p>
      {resultado.etiqueta && <p className={claseEstado}>{resultado.etiqueta}</p>}
    </article>
  )
}
