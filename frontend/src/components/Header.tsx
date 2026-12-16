import { ThemeToggle } from './ThemeToggle'

export type Aba = 'dashboard' | 'cursos' | 'compras'

const abas: { id: Aba; titulo: string }[] = [
  { id: 'dashboard', titulo: 'Dashboard' },
  { id: 'cursos', titulo: 'Cursos' },
  { id: 'compras', titulo: 'Compras' },
]

interface HeaderProps {
  abaAtual: Aba
  onTrocarAba: (aba: Aba) => void
}

// Barra do topo: nome do sistema, abas e botão de tema.
export function Header({ abaAtual, onTrocarAba }: HeaderProps) {
  return (
    <header className="border-b border-slate-200 bg-white dark:border-slate-700 dark:bg-slate-800">
      <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-4 px-4 py-3">
        <span className="text-xl font-bold text-teal-600 dark:text-teal-400">ParcelaFácil</span>

        <nav className="flex gap-1">
          {abas.map((aba) => {
            const ativa = aba.id === abaAtual
            return (
              <button
                key={aba.id}
                type="button"
                onClick={() => onTrocarAba(aba.id)}
                aria-current={ativa ? 'page' : undefined}
                className={
                  ativa
                    ? 'rounded-md bg-teal-600/10 px-4 py-2 text-sm font-semibold text-teal-600 dark:bg-teal-400/10 dark:text-teal-400'
                    : 'rounded-md px-4 py-2 text-sm text-slate-500 hover:text-teal-600 dark:text-slate-400 dark:hover:text-teal-400'
                }
              >
                {aba.titulo}
              </button>
            )
          })}
        </nav>

        <ThemeToggle />
      </div>
    </header>
  )
}
