import { expect, test } from '@playwright/test'

test('HU-1: muestra partidos jugados con marcador, ganador y empate', async ({ page }) => {
  await page.goto('/')

  const ganadoLocal = page.getByRole('article', { name: 'Fecha 1: Camba Cuá FC contra River Plate' })
  await expect(ganadoLocal).toContainText('2 - 1')
  await expect(ganadoLocal).toContainText('Ganó Camba Cuá FC')

  const ganadoVisitante = page.getByRole('article', { name: 'Fecha 1: Curupay contra Sportivo' })
  await expect(ganadoVisitante).toContainText('0 - 2')
  await expect(ganadoVisitante).toContainText('Ganó Sportivo')

  const empatado = page.getByRole('article', { name: 'Fecha 1: Deportivo Mandiyú contra Boca Juniors' })
  await expect(empatado).toContainText('1 - 1')
  await expect(empatado).toContainText('Empate')
})

test('HU-2: muestra partidos sin jugar con texto explícito en español', async ({ page }) => {
  await page.goto('/')

  const pendiente = page.getByRole('article', { name: 'Fecha 3: Camba Cuá FC contra Deportivo Mandiyú' })
  await expect(pendiente).toContainText('Sin jugar')
  await expect(pendiente).not.toContainText(/null/i)
  await expect(pendiente).not.toContainText(/Ganó/i)
})
