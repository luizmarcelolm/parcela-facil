import { useEffect, useState } from 'react'
import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import type { GraficoMes } from '../types/api'
import { formatarMoeda } from '../utils/formatar'

// Cores das barras, validadas para daltonismo e contraste em cada tema.
// Recebido = verde-água (destaque do sistema); A receber = violeta.
const cores = {
  claro: { recebido: '#0D9488', aReceber: '#6a4ce2', grade: '#E2E8F0', texto: '#64748B', cursor: '#F1F5F9' },
  escuro: { recebido: '#0D9488', aReceber: '#9887ef', grade: '#334155', texto: '#94A3B8', cursor: '#0F172A' },
}

const nomesMeses = ['jan', 'fev', 'mar', 'abr', 'mai', 'jun', 'jul', 'ago', 'set', 'out', 'nov', 'dez']

// "2026-12" → "dez/26"
function mesCurto(mes: string): string {
  const [ano, numero] = mes.split('-')
  return `${nomesMeses[Number(numero) - 1]}/${ano.slice(2)}`
}

// Eixo Y compacto: 142950 centavos → "R$ 1,4 mil"
const formatadorEixo = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
  notation: 'compact',
})

// Acompanha a classe "dark" do <html> (o botão de tema pode mudar a qualquer momento),
// porque as cores do gráfico são passadas como valores, não como classes do Tailwind.
function useTemaEscuro(): boolean {
  const [escuro, setEscuro] = useState(() => document.documentElement.classList.contains('dark'))

  useEffect(() => {
    const observador = new MutationObserver(() =>
      setEscuro(document.documentElement.classList.contains('dark')),
    )
    observador.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
    return () => observador.disconnect()
  }, [])

  return escuro
}

// Gráfico de barras: recebido × a receber por mês (pelo vencimento das parcelas).
export function GraficoMensal({ dados }: { dados: GraficoMes[] }) {
  const tema = useTemaEscuro() ? cores.escuro : cores.claro

  return (
    <div className="rounded-lg border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-800">
      <h2 className="font-semibold">Recebido × a receber por mês</h2>
      <p className="text-sm text-slate-500 dark:text-slate-400">
        Parcelas pelo mês de vencimento: 5 meses antes, o atual e 6 depois. Atrasadas contam como a receber.
      </p>

      {/* Legenda: a cor fica no quadradinho, o texto na cor normal. */}
      <div className="mt-4 flex gap-6 text-sm">
        <span className="flex items-center gap-2">
          <span className="h-3 w-3 rounded-sm" style={{ backgroundColor: tema.recebido }} />
          Recebido
        </span>
        <span className="flex items-center gap-2">
          <span className="h-3 w-3 rounded-sm" style={{ backgroundColor: tema.aReceber }} />
          A receber
        </span>
      </div>

      <div className="mt-2 h-72" role="img" aria-label="Gráfico de barras com o valor recebido e a receber em cada mês. Os mesmos dados estão na tabela abaixo.">
        <ResponsiveContainer width="100%" height="100%">
          <BarChart data={dados} barGap={2} margin={{ top: 8, right: 8, left: 8, bottom: 0 }}>
            <CartesianGrid vertical={false} stroke={tema.grade} />
            <XAxis
              dataKey="mes"
              tickFormatter={mesCurto}
              tick={{ fill: tema.texto, fontSize: 12 }}
              axisLine={{ stroke: tema.grade }}
              tickLine={false}
            />
            <YAxis
              tickFormatter={(centavos: number) => formatadorEixo.format(centavos / 100)}
              tick={{ fill: tema.texto, fontSize: 12 }}
              axisLine={false}
              tickLine={false}
              width={80}
            />
            <Tooltip
              cursor={{ fill: tema.cursor }}
              content={({ active, payload, label }) =>
                active && payload?.length ? (
                  <div className="rounded-md border border-slate-200 bg-white px-3 py-2 text-sm shadow-md dark:border-slate-700 dark:bg-slate-900">
                    <p className="font-semibold">{mesCurto(String(label))}</p>
                    {payload.map((item) => (
                      <p key={String(item.dataKey)} className="flex items-center gap-2">
                        <span className="h-2.5 w-2.5 rounded-sm" style={{ backgroundColor: item.color }} />
                        {item.name}: {formatarMoeda(Number(item.value))}
                      </p>
                    ))}
                  </div>
                ) : null
              }
            />
            {/* Barras finas (até 24px), topo arredondado e base reta. */}
            <Bar dataKey="recebidoCentavos" name="Recebido" fill={tema.recebido} maxBarSize={24} radius={[4, 4, 0, 0]} />
            <Bar dataKey="aReceberCentavos" name="A receber" fill={tema.aReceber} maxBarSize={24} radius={[4, 4, 0, 0]} />
          </BarChart>
        </ResponsiveContainer>
      </div>

      {/* Os mesmos dados em tabela (acessível sem depender de cor ou do mouse). */}
      <details className="mt-4 text-sm">
        <summary className="cursor-pointer text-teal-600 dark:text-teal-400">Ver dados em tabela</summary>
        <table className="mt-2 w-full tabular-nums">
          <thead>
            <tr className="text-left text-slate-500 dark:text-slate-400">
              <th className="py-1 font-normal">Mês</th>
              <th className="py-1 text-right font-normal">Recebido</th>
              <th className="py-1 text-right font-normal">A receber</th>
            </tr>
          </thead>
          <tbody>
            {dados.map((linha) => (
              <tr key={linha.mes} className="border-t border-slate-200 dark:border-slate-700">
                <td className="py-1">{mesCurto(linha.mes)}</td>
                <td className="py-1 text-right">{formatarMoeda(linha.recebidoCentavos)}</td>
                <td className="py-1 text-right">{formatarMoeda(linha.aReceberCentavos)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </details>
    </div>
  )
}
