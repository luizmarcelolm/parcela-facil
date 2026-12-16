import { useEffect, useState } from 'react'
import { CursoCard } from '../components/CursoCard'
import { ModalCompra } from '../components/ModalCompra'
import { listarCursos } from '../services/api'
import type { Curso } from '../types/api'

// Aba Cursos: grade com os cursos; clicar em um abre o modal de compra.
export function Cursos() {
  const [cursos, setCursos] = useState<Curso[]>([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [cursoSelecionado, setCursoSelecionado] = useState<Curso | null>(null)

  // Busca os cursos uma vez, quando a tela abre.
  useEffect(() => {
    listarCursos()
      .then(setCursos)
      .catch((e: Error) => setErro(e.message))
      .finally(() => setCarregando(false))
  }, [])

  return (
    <section>
      <h1 className="text-2xl font-bold">Cursos</h1>
      <p className="mt-1 text-slate-500 dark:text-slate-400">
        Escolha um curso e parcele no Pix ou no boleto.
      </p>

      {carregando && <p className="mt-6 text-slate-500 dark:text-slate-400">Carregando...</p>}

      {erro && (
        <p role="alert" className="mt-6 text-red-600 dark:text-red-400">
          Não foi possível carregar os cursos: {erro}
        </p>
      )}

      {/* 1 coluna no celular, 2 em telas médias, 3 no desktop. */}
      <div className="mt-6 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
        {cursos.map((curso) => (
          <CursoCard key={curso.id} curso={curso} onSelecionar={setCursoSelecionado} />
        ))}
      </div>

      {cursoSelecionado && (
        <ModalCompra curso={cursoSelecionado} onFechar={() => setCursoSelecionado(null)} />
      )}
    </section>
  )
}
