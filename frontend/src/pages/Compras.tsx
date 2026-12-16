import { useEffect, useState } from 'react'
import { ModalAluno } from '../components/ModalAluno'
import { listarAlunos } from '../services/api'
import type { Aluno } from '../types/api'

interface ResultadoBusca {
  busca: string // texto que gerou este resultado
  alunos: Aluno[]
  erro: string
}

// Aba Compras: lista de alunos com busca; clicar em um abre o modal com as compras.
export function Compras() {
  const [busca, setBusca] = useState('')
  const [resultado, setResultado] = useState<ResultadoBusca | null>(null)
  const [alunoSelecionado, setAlunoSelecionado] = useState<Aluno | null>(null)

  // Enquanto o resultado guardado não for do texto digitado agora, está carregando.
  const carregando = resultado?.busca !== busca

  // Busca na API 300 ms depois que a pessoa para de digitar
  // (em vez de uma requisição a cada tecla).
  useEffect(() => {
    let ativo = true
    const espera = setTimeout(() => {
      listarAlunos(busca)
        .then((alunos) => {
          if (ativo) setResultado({ busca, alunos, erro: '' })
        })
        .catch((e: Error) => {
          if (ativo) setResultado({ busca, alunos: [], erro: e.message })
        })
    }, 300)

    // Se o texto mudar antes dos 300 ms, cancela a busca anterior.
    return () => {
      ativo = false
      clearTimeout(espera)
    }
  }, [busca])

  return (
    <section>
      <h1 className="text-2xl font-bold">Compras</h1>
      <p className="mt-1 text-slate-500 dark:text-slate-400">
        Clique em um aluno para ver as compras e as parcelas.
      </p>

      <label htmlFor="busca" className="sr-only">
        Buscar aluno
      </label>
      <input
        id="busca"
        type="search"
        value={busca}
        onChange={(e) => setBusca(e.target.value)}
        placeholder="Buscar por nome, CPF, e-mail ou telefone"
        className="mt-6 w-full rounded-md border border-slate-200 bg-white px-4 py-2 text-slate-900 outline-none focus:border-teal-600 dark:border-slate-700 dark:bg-slate-800 dark:text-slate-200 dark:focus:border-teal-400"
      />

      <div className="mt-4 rounded-lg border border-slate-200 bg-white dark:border-slate-800 dark:bg-slate-800">
        {carregando && <p className="p-4 text-slate-500 dark:text-slate-400">Carregando...</p>}

        {!carregando && resultado.erro && (
          <p role="alert" className="p-4 text-red-600 dark:text-red-400">
            Não foi possível carregar os alunos: {resultado.erro}
          </p>
        )}

        {!carregando && !resultado.erro && resultado.alunos.length === 0 && (
          <p className="p-4 text-slate-500 dark:text-slate-400">Nenhum aluno encontrado.</p>
        )}

        {!carregando && resultado.alunos.length > 0 && (
          // Lista com rolagem própria quando há muitos alunos.
          <ul className="max-h-[60vh] overflow-y-auto">
            {resultado.alunos.map((aluno) => (
              <li key={aluno.id} className="border-b border-slate-200 last:border-0 dark:border-slate-700">
                <button
                  type="button"
                  onClick={() => setAlunoSelecionado(aluno)}
                  className="flex w-full flex-wrap justify-between gap-2 px-4 py-3 text-left hover:bg-slate-50 dark:hover:bg-slate-900"
                >
                  <span className="font-semibold">{aluno.nome}</span>
                  <span className="text-sm text-slate-500 dark:text-slate-400">
                    CPF {aluno.cpf} · {aluno.email} · {aluno.telefone}
                  </span>
                </button>
              </li>
            ))}
          </ul>
        )}
      </div>

      {alunoSelecionado && (
        <ModalAluno aluno={alunoSelecionado} onFechar={() => setAlunoSelecionado(null)} />
      )}
    </section>
  )
}
