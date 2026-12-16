import { useEffect, useState } from 'react'
import { CardNumero } from '../components/CardNumero'
import { GraficoMensal } from '../components/GraficoMensal'
import { obterDashboard } from '../services/api'
import type { Dashboard as DadosDashboard, Periodo } from '../types/api'
import { formatarData, formatarMoeda } from '../utils/formatar'

const periodos: { id: Periodo; titulo: string }[] = [
  { id: 'dia', titulo: 'Dia' },
  { id: 'semana', titulo: 'Semana' },
  { id: 'mes', titulo: 'Mês' },
  { id: 'ano', titulo: 'Ano' },
]

interface ResultadoDashboard {
  periodo: Periodo // período que gerou este resultado
  dados: DadosDashboard | null
  erro: string
}

// Aba Dashboard: números do período escolhido, saldos atuais e gráfico por mês.
// Os dados são buscados de novo toda vez que a aba abre, então refletem
// compras e pagamentos feitos nas outras abas.
export function Dashboard() {
  const [periodo, setPeriodo] = useState<Periodo>('mes')
  const [resultado, setResultado] = useState<ResultadoDashboard | null>(null)

  // Enquanto o resultado guardado não for do período escolhido, está carregando.
  const carregando = resultado?.periodo !== periodo

  useEffect(() => {
    let ativo = true
    obterDashboard(periodo)
      .then((dados) => {
        if (ativo) setResultado({ periodo, dados, erro: '' })
      })
      .catch((e: Error) => {
        if (ativo) setResultado({ periodo, dados: null, erro: e.message })
      })
    return () => {
      ativo = false
    }
  }, [periodo])

  const dados = carregando ? null : resultado.dados

  return (
    <section>
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold">Dashboard</h1>
          <p className="mt-1 text-slate-500 dark:text-slate-400">
            {dados
              ? `Período: desde ${formatarData(dados.inicioPeriodo.slice(0, 10))} até hoje`
              : 'Resumo das vendas e dos recebimentos.'}
          </p>
        </div>

        {/* Filtro de período */}
        <div role="group" aria-label="Período" className="flex rounded-md border border-slate-200 bg-white p-1 dark:border-slate-700 dark:bg-slate-800">
          {periodos.map((p) => (
            <button
              key={p.id}
              type="button"
              onClick={() => setPeriodo(p.id)}
              aria-pressed={p.id === periodo}
              className={
                p.id === periodo
                  ? 'rounded px-4 py-1.5 text-sm font-semibold text-white bg-teal-600 dark:bg-teal-500'
                  : 'rounded px-4 py-1.5 text-sm text-slate-500 hover:text-teal-600 dark:text-slate-400 dark:hover:text-teal-400'
              }
            >
              {p.titulo}
            </button>
          ))}
        </div>
      </div>

      {carregando && <p className="mt-6 text-slate-500 dark:text-slate-400">Carregando...</p>}

      {!carregando && resultado.erro && (
        <p role="alert" className="mt-6 text-red-600 dark:text-red-400">
          Não foi possível carregar o dashboard: {resultado.erro}
        </p>
      )}

      {dados && (
        <>
          <div className="mt-6 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            <CardNumero rotulo="Total vendido" valor={formatarMoeda(dados.totalVendidoCentavos)} detalhe="no período" />
            <CardNumero rotulo="Recebido" valor={formatarMoeda(dados.recebidoCentavos)} detalhe="no período" />
            <CardNumero rotulo="A receber" valor={formatarMoeda(dados.aReceberCentavos)} detalhe="saldo atual, parcelas no prazo" />
            <CardNumero rotulo="Atrasado" valor={formatarMoeda(dados.atrasadoCentavos)} detalhe="saldo atual, parcelas vencidas" destaque="atrasado" />
          </div>

          <div className="mt-4 grid gap-4 sm:grid-cols-2">
            <CardNumero rotulo="Compras" valor={String(dados.quantidadeCompras)} detalhe="no período" />
            <CardNumero rotulo="Novos alunos" valor={String(dados.novosAlunos)} detalhe="no período" />
          </div>

          <div className="mt-4">
            <GraficoMensal dados={dados.grafico} />
          </div>
        </>
      )}
    </section>
  )
}
