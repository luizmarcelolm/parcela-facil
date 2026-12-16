// Formatação para exibir na tela. Os valores continuam em centavos (inteiros)
// em todo o sistema; a divisão por 100 acontece só aqui, para mostrar.

const formatadorMoeda = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
})

// 120000 → "R$ 1.200,00"
export function formatarMoeda(centavos: number): string {
  return formatadorMoeda.format(centavos / 100)
}

// "2027-01-16" → "16/01/2027"
// "2026-12-16T01:54:12Z" (data e hora em UTC) → data no fuso do navegador, ex.: "15/12/2026"
export function formatarData(texto: string): string {
  if (texto.length === 10) {
    // Só data: separa as partes para não sofrer conversão de fuso horário.
    const [ano, mes, dia] = texto.split('-')
    return `${dia}/${mes}/${ano}`
  }

  return new Date(texto).toLocaleDateString('pt-BR')
}
