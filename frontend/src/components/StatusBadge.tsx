import type { StatusParcela } from '../types/api'

// Cor de cada status: Paga = verde-água, Pendente = cinza, Atrasada = vermelho.
const classes: Record<StatusParcela, string> = {
  Paga: 'bg-teal-600/10 text-teal-600 dark:bg-teal-400/10 dark:text-teal-400',
  Pendente: 'bg-slate-500/10 text-slate-500 dark:bg-slate-400/10 dark:text-slate-400',
  Atrasada: 'bg-red-600/10 text-red-600 dark:bg-red-400/10 dark:text-red-400',
}

// Etiqueta com o status da parcela (cor + texto, para não depender só da cor).
export function StatusBadge({ status }: { status: StatusParcela }) {
  return (
    <span className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-semibold ${classes[status]}`}>
      {status}
    </span>
  )
}
