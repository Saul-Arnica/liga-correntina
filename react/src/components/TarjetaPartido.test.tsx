import { render, screen, within } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import type { Equipo, Partido } from '../types'
import { TarjetaPartido } from './TarjetaPartido'

const EQUIPOS: Equipo[] = [
  { id: 'camba-cua', nombre: 'Camba Cuá FC' },
  { id: 'river', nombre: 'River Plate' },
  { id: 'curupay', nombre: 'Curupay' },
  { id: 'sportivo', nombre: 'Sportivo' },
  { id: 'mandiyu', nombre: 'Deportivo Mandiyú' },
  { id: 'boca', nombre: 'Boca Juniors' },
]

describe('TarjetaPartido', () => {
  it('CA-1: muestra fecha, equipos, marcador y ganador cuando gana el local', () => {
    const partido: Partido = {
      id: 1,
      fecha: 1,
      local: 'camba-cua',
      visitante: 'river',
      golesLocal: 2,
      golesVisitante: 1,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: /Camba Cuá FC contra River Plate/i })
    expect(within(tarjeta).getByText('Fecha 1')).toBeInTheDocument()
    expect(within(tarjeta).getByText('Camba Cuá FC')).toBeInTheDocument()
    expect(within(tarjeta).getByText('River Plate')).toBeInTheDocument()
    expect(within(tarjeta).getByText('2 - 1')).toBeInTheDocument()
    expect(within(tarjeta).getByText('Ganó Camba Cuá FC')).toBeInTheDocument()
  })

  it('CA-2: muestra marcador y ganador cuando gana el visitante', () => {
    const partido: Partido = {
      id: 4,
      fecha: 1,
      local: 'curupay',
      visitante: 'sportivo',
      golesLocal: 0,
      golesVisitante: 2,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: /Curupay contra Sportivo/i })
    expect(within(tarjeta).getByText('0 - 2')).toBeInTheDocument()
    expect(within(tarjeta).getByText('Ganó Sportivo')).toBeInTheDocument()
  })

  it('CA-3: muestra marcador y Empate sin ganador cuando empatan', () => {
    const partido: Partido = {
      id: 2,
      fecha: 1,
      local: 'mandiyu',
      visitante: 'boca',
      golesLocal: 1,
      golesVisitante: 1,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: /Deportivo Mandiyú contra Boca Juniors/i })
    expect(within(tarjeta).getByText('1 - 1')).toBeInTheDocument()
    expect(within(tarjeta).getByText('Empate')).toBeInTheDocument()
    expect(within(tarjeta).queryByText(/Ganó/i)).not.toBeInTheDocument()
  })

  it('CA-4: muestra Sin jugar sin null ni ganador cuando el partido no se jugó', () => {
    const partido: Partido = {
      id: 9,
      fecha: 3,
      local: 'camba-cua',
      visitante: 'mandiyu',
      golesLocal: null,
      golesVisitante: null,
    }

    render(<TarjetaPartido partido={partido} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: /Camba Cuá FC contra Deportivo Mandiyú/i })
    expect(within(tarjeta).getByText('Sin jugar')).toBeInTheDocument()
    expect(tarjeta).not.toHaveTextContent(/null/i)
    expect(within(tarjeta).queryByText(/Ganó/i)).not.toBeInTheDocument()
  })
})
