import { useEffect, useState } from 'react'
import { listarComprasDoAluno, pagarParcela } from '../services/api'
import type { Aluno, Compra, Parcela } from '../types/api'
import { formatarData, formatarMoeda } from '../utils/formatar'
import { Modal } from './Modal'
import { StatusBadge } from './StatusBadge'

interface ModalAlunoProps {
  aluno: Aluno
  onFechar: () => void
}

interface ResultadoCompras {
  compras: Compra[]
  erro: string
}

// Modal com as compras do aluno e as parcelas de cada uma,
// com o botão "Marcar como paga".
export function ModalAluno({ aluno, onFechar }: ModalAlunoProps) {
  // null = ainda carregando
  const [resultado, setResultado] = useState<ResultadoCompras | null>(null)
  // Id da parcela que está sendo paga agora (para desabilitar o botão dela).
  const [pagandoId, setPagandoId] = useState<number | null>(null)
  const [erroPagamento, setErroPagamento] = useState('')

  // Busca as compras uma vez, quando o modal abre.
  useEffect(() => {
    listarComprasDoAluno(aluno.id)
      .then((compras) => setResultado({ compras, erro: '' }))
      .catch((e: Error) => setResultado({ compras: [], erro: e.message }))
  }, [aluno.id])

  async function marcarComoPaga(parcela: Parcela) {
    setErroPagamento('')
    setPagandoId(parcela.id)
    try {
      const parcelaPaga = await pagarParcela(parcela.id)
      // Troca, na tela, a parcela antiga pela resposta da API (status "Paga" e data).
      setResultado((atual) =>
        atual && {
          ...atual,
          compras: atual.compras.map((compra) => ({
            ...compra,
            parcelas: compra.parcelas.map((p) => (p.id === parcelaPaga.id ? parcelaPaga : p)),
          })),
        },
      )
    } catch (e) {
      setErroPagamento(`Parcela ${parcela.numero}: ${(e as Error).message}`)
    } finally {
      setPagandoId(null)
    }
  }

  return (
    <Modal titulo={aluno.nome} onFechar={onFechar}>
      <p className="text-sm text-slate-500 dark:text-slate-400">
        CPF {aluno.cpf} · {aluno.email} · {aluno.telefone}
      </p>

      {resultado === null && <p className="mt-4 text-slate-500 dark:text-slate-400">Carregando...</p>}

      {resultado?.erro && (
        <p role="alert" className="mt-4 text-red-600 dark:text-red-400">
          Não foi possível carregar as compras: {resultado.erro}
        </p>
      )}

      {resultado && !resultado.erro && resultado.compras.length === 0 && (
        <p className="mt-4 text-slate-500 dark:text-slate-400">Este aluno ainda não tem compras.</p>
      )}

      {erroPagamento && (
        <p role="alert" className="mt-4 text-red-600 dark:text-red-400">
          Não foi possível marcar como paga. {erroPagamento}
        </p>
      )}

      {resultado?.compras.map((compra) => (
        <article
          key={compra.id}
          data-testid="compra"
          className="mt-4 rounded-md border border-slate-200 p-4 dark:border-slate-700"
        >
          <div className="flex flex-wrap items-baseline justify-between gap-2">
            <h3 className="font-semibold">{compra.cursoNome}</h3>
            <span className="font-semibold text-teal-600 dark:text-teal-400">
              {formatarMoeda(compra.valorTotalCentavos)}
            </span>
          </div>
          <p className="text-sm text-slate-500 dark:text-slate-400">
            Comprado em {formatarData(compra.dataCompra)} · {compra.numeroParcelas}x no{' '}
            {compra.formaPagamento === 'Pix' ? 'Pix' : 'boleto'}
          </p>

          <ul className="mt-3">
            {compra.parcelas.map((parcela) => (
              <li
                key={parcela.id}
                data-testid={`parcela-${parcela.id}`}
                className="flex flex-wrap items-center justify-between gap-2 border-t border-slate-200 py-2 text-sm dark:border-slate-700"
              >
                <span className="w-44">
                  {parcela.numero}ª · vence em {formatarData(parcela.vencimento)}
                </span>
                <span className="w-24 text-right">{formatarMoeda(parcela.valorCentavos)}</span>
                <span className="w-20 text-center">
                  <StatusBadge status={parcela.status} />
                </span>
                <span className="w-40 text-right">
                  {parcela.status === 'Paga' ? (
                    <span className="text-slate-500 dark:text-slate-400">
                      paga em {formatarData(parcela.dataPagamento!)}
                    </span>
                  ) : (
                    <button
                      type="button"
                      onClick={() => marcarComoPaga(parcela)}
                      disabled={pagandoId !== null}
                      className="rounded-md border border-teal-600 px-3 py-1 text-teal-600 hover:bg-teal-600 hover:text-white disabled:cursor-not-allowed disabled:opacity-50 dark:border-teal-400 dark:text-teal-400 dark:hover:bg-teal-500 dark:hover:text-white"
                    >
                      {pagandoId === parcela.id ? 'Salvando...' : 'Marcar como paga'}
                    </button>
                  )}
                </span>
              </li>
            ))}
          </ul>
        </article>
      ))}

      <div className="mt-6 flex justify-end">
        <button
          type="button"
          onClick={onFechar}
          className="rounded-md border border-slate-200 px-4 py-2 text-slate-500 hover:text-slate-900 dark:border-slate-700 dark:text-slate-400 dark:hover:text-slate-200"
        >
          Cancelar
        </button>
      </div>
    </Modal>
  )
}
