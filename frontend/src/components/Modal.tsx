import { useEffect, type ReactNode } from 'react'

interface ModalProps {
  titulo: string
  onFechar: () => void
  children: ReactNode
}

// Janela por cima da tela. Fecha no X e na tecla Esc
// (o botão Cancelar fica no conteúdo de cada modal e também chama onFechar).
export function Modal({ titulo, onFechar, children }: ModalProps) {
  // Escuta a tecla Esc enquanto o modal está aberto.
  useEffect(() => {
    function aoApertarTecla(evento: KeyboardEvent) {
      if (evento.key === 'Escape') {
        onFechar()
      }
    }

    document.addEventListener('keydown', aoApertarTecla)
    // Ao fechar o modal, para de escutar.
    return () => document.removeEventListener('keydown', aoApertarTecla)
  }, [onFechar])

  return (
    <div className="fixed inset-0 z-10 flex items-center justify-center bg-slate-900/60 p-4">
      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="titulo-modal"
        className="flex max-h-[90vh] w-full max-w-2xl flex-col rounded-lg border border-slate-200 bg-white shadow-xl dark:border-slate-700 dark:bg-slate-800"
      >
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4 dark:border-slate-700">
          <h2 id="titulo-modal" className="text-lg font-semibold">
            {titulo}
          </h2>
          <button
            type="button"
            onClick={onFechar}
            aria-label="Fechar"
            className="rounded-md px-2 text-2xl leading-none text-slate-500 hover:text-slate-900 dark:text-slate-400 dark:hover:text-slate-200"
          >
            ×
          </button>
        </div>

        {/* Rola só o conteúdo quando ele é maior que a tela. */}
        <div className="overflow-y-auto px-6 py-4">{children}</div>
      </div>
    </div>
  )
}
