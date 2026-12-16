import { urlDaImagem } from '../services/api'
import type { Curso } from '../types/api'
import { formatarMoeda } from '../utils/formatar'

interface CursoCardProps {
  curso: Curso
  onSelecionar: (curso: Curso) => void
}

// Card de um curso na grade. O card inteiro é um botão: clicar abre o modal de compra.
export function CursoCard({ curso, onSelecionar }: CursoCardProps) {
  return (
    <button
      type="button"
      onClick={() => onSelecionar(curso)}
      className="flex flex-col rounded-lg border border-slate-200 bg-white p-6 text-left transition hover:border-teal-600 hover:shadow-md dark:border-slate-800 dark:bg-slate-800 dark:hover:border-teal-400"
    >
      <div className="flex h-14 w-14 items-center justify-center rounded-lg bg-teal-600/10 dark:bg-teal-400/10">
        <img src={urlDaImagem(curso.imagemUrl)} alt="" className="h-8 w-8" />
      </div>

      <h2 className="mt-4 text-lg font-semibold">{curso.nome}</h2>
      <p className="mt-1 flex-1 text-sm text-slate-500 dark:text-slate-400">{curso.descricao}</p>

      <p className="mt-4 text-xl font-bold text-teal-600 dark:text-teal-400">
        {formatarMoeda(curso.precoCentavos)}
      </p>
      <p className="text-xs text-slate-500 dark:text-slate-400">em até 12x no Pix ou boleto</p>
    </button>
  )
}
