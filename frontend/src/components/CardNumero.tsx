interface CardNumeroProps {
  rotulo: string
  valor: string
  detalhe: string // ex.: "no período" ou "saldo atual"
  destaque?: 'normal' | 'atrasado'
}

// Card de um número do dashboard: rótulo, valor grande e uma explicação curta.
export function CardNumero({ rotulo, valor, detalhe, destaque = 'normal' }: CardNumeroProps) {
  const corValor =
    destaque === 'atrasado' ? 'text-red-600 dark:text-red-400' : 'text-teal-600 dark:text-teal-400'

  return (
    <div className="rounded-lg border border-slate-200 bg-white p-5 dark:border-slate-800 dark:bg-slate-800">
      <p className="text-sm text-slate-500 dark:text-slate-400">{rotulo}</p>
      <p className={`mt-1 text-2xl font-bold ${corValor}`}>{valor}</p>
      <p className="mt-1 text-xs text-slate-500 dark:text-slate-400">{detalhe}</p>
    </div>
  )
}
