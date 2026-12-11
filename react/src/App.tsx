import { ListaEquipos } from './components/ListaEquipos'
import { TarjetaPartido } from './components/TarjetaPartido'
import equipos from './data/equipos.json'
import partidos from './data/partidos.json'

export function App() {
  return (
    <main>
      <h1>Liga Correntina</h1>
      <ListaEquipos equipos={equipos} />
      <section className="lista-partidos" aria-labelledby="titulo-partidos">
        <h2 id="titulo-partidos">Partidos</h2>
        {partidos.map((partido) => (
          <TarjetaPartido key={partido.id} partido={partido} equipos={equipos} />
        ))}
      </section>
    </main>
  )
}
