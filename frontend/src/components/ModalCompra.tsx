import { useEffect, useState, type FormEvent, type ReactNode } from 'react'
import { criarCompra, simularCompra } from '../services/api'
import type { Compra, Curso, FormaPagamento, Simulacao } from '../types/api'
import { formatarData, formatarMoeda } from '../utils/formatar'
import { Modal } from './Modal'

interface ModalCompraProps {
  curso: Curso
  onFechar: () => void
}

interface ResultadoSimulacao {
  numeroParcelas: number
  simulacao: Simulacao | null
  erro: string
}

interface ErrosCampos {
  nome?: string
  cpf?: string
  email?: string
  telefone?: string
}

const classeInput =
  'mt-1 w-full rounded-md border border-slate-200 bg-white px-3 py-2 text-slate-900 outline-none focus:border-teal-600 dark:border-slate-700 dark:bg-slate-900 dark:text-slate-200 dark:focus:border-teal-400'

// Modal de compra: dados do aluno, forma de pagamento, número de parcelas,
// simulação vinda da API e confirmação.
export function ModalCompra({ curso, onFechar }: ModalCompraProps) {
  // Dados do formulário
  const [nome, setNome] = useState('')
  const [cpf, setCpf] = useState('')
  const [email, setEmail] = useState('')
  const [telefone, setTelefone] = useState('')
  const [formaPagamento, setFormaPagamento] = useState<FormaPagamento>('Pix')
  const [numeroParcelas, setNumeroParcelas] = useState(10)
  const [errosCampos, setErrosCampos] = useState<ErrosCampos>({})

  // Simulação: guarda a resposta junto com o número de parcelas a que ela se refere.
  const [resultadoSimulacao, setResultadoSimulacao] = useState<ResultadoSimulacao | null>(null)
  // Enquanto a resposta guardada não for do número de parcelas escolhido, está carregando.
  const carregandoSimulacao = resultadoSimulacao?.numeroParcelas !== numeroParcelas
  const simulacao = carregandoSimulacao ? null : resultadoSimulacao.simulacao
  const erroSimulacao = carregandoSimulacao ? '' : resultadoSimulacao.erro

  // Envio
  const [enviando, setEnviando] = useState(false)
  const [erroEnvio, setErroEnvio] = useState('')
  const [compraRealizada, setCompraRealizada] = useState<Compra | null>(null)

  // Busca a simulação na API sempre que o número de parcelas muda.
  useEffect(() => {
    // Se o usuário trocar as parcelas rápido, ignora as respostas antigas.
    let ativo = true

    simularCompra(curso.id, numeroParcelas)
      .then((simulacao) => {
        if (ativo) setResultadoSimulacao({ numeroParcelas, simulacao, erro: '' })
      })
      .catch((e: Error) => {
        if (ativo) setResultadoSimulacao({ numeroParcelas, simulacao: null, erro: e.message })
      })

    return () => {
      ativo = false
    }
  }, [curso.id, numeroParcelas])

  // Não deixa fechar no meio do envio (a compra seria criada sem o usuário ver o resultado).
  function fechar() {
    if (!enviando) onFechar()
  }

  // Ao editar um campo, some a mensagem de erro dele (volta a validar no Confirmar).
  function limparErro(campo: keyof ErrosCampos) {
    setErrosCampos((erros) => ({ ...erros, [campo]: undefined }))
  }

  function validar(): ErrosCampos {
    const erros: ErrosCampos = {}
    if (nome.trim() === '') erros.nome = 'Informe o nome.'
    if (cpf.length !== 11) erros.cpf = 'O CPF deve ter 11 números.'
    if (!/^[^\s@]+@[^\s@]+$/.test(email.trim())) erros.email = 'Informe um e-mail válido.'
    if (telefone === '') erros.telefone = 'Informe o telefone.'
    return erros
  }

  async function confirmar(evento: FormEvent) {
    evento.preventDefault() // o formulário não recarrega a página
    setErroEnvio('')

    const erros = validar()
    setErrosCampos(erros)
    if (Object.keys(erros).length > 0) return

    setEnviando(true)
    try {
      const compra = await criarCompra({
        cursoId: curso.id,
        numeroParcelas,
        formaPagamento,
        aluno: { nome: nome.trim(), cpf, email: email.trim(), telefone },
      })
      setCompraRealizada(compra)
    } catch (e) {
      setErroEnvio((e as Error).message)
    } finally {
      setEnviando(false)
    }
  }

  // ---------- Tela de sucesso ----------
  if (compraRealizada) {
    return (
      <Modal titulo={curso.nome} onFechar={onFechar}>
        <div className="py-6 text-center">
          <p className="text-2xl font-bold text-teal-600 dark:text-teal-400">Compra realizada!</p>
          <p className="mt-3 text-slate-500 dark:text-slate-400">
            {nome.trim()} · {resumoParcelas(compraRealizada.parcelas.map((p) => p.valorCentavos))} no{' '}
            {compraRealizada.formaPagamento === 'Pix' ? 'Pix' : 'boleto'}
          </p>
          <p className="text-slate-500 dark:text-slate-400">
            1º vencimento em {formatarData(compraRealizada.parcelas[0].vencimento)}
          </p>
          <button
            type="button"
            onClick={onFechar}
            className="mt-6 rounded-md bg-teal-600 px-6 py-2 font-semibold text-white hover:bg-teal-700 dark:bg-teal-500 dark:hover:bg-teal-400"
          >
            Fechar
          </button>
        </div>
      </Modal>
    )
  }

  // ---------- Formulário ----------
  return (
    <Modal titulo={`Comprar: ${curso.nome}`} onFechar={fechar}>
      <form onSubmit={confirmar} noValidate>
        <p className="text-slate-500 dark:text-slate-400">
          Valor total: <strong className="text-teal-600 dark:text-teal-400">{formatarMoeda(curso.precoCentavos)}</strong>
        </p>

        <fieldset className="mt-4 grid gap-4 sm:grid-cols-2">
          <legend className="mb-2 font-semibold">Dados do aluno</legend>

          <Campo id="nome" rotulo="Nome" erro={errosCampos.nome}>
            <input id="nome" value={nome} onChange={(e) => { setNome(e.target.value); limparErro('nome') }} autoFocus
              aria-invalid={!!errosCampos.nome} className={classeInput} />
          </Campo>

          <Campo id="cpf" rotulo="CPF (só números)" erro={errosCampos.cpf}>
            {/* Remove tudo que não é número e limita a 11 números (funciona também ao colar "123.456.789-00"). */}
            <input id="cpf" value={cpf} onChange={(e) => { setCpf(somenteNumeros(e.target.value)); limparErro('cpf') }}
              inputMode="numeric" placeholder="12345678900"
              aria-invalid={!!errosCampos.cpf} className={classeInput} />
          </Campo>

          <Campo id="email" rotulo="E-mail" erro={errosCampos.email}>
            <input id="email" type="email" value={email} onChange={(e) => { setEmail(e.target.value); limparErro('email') }}
              placeholder="nome@email.com" aria-invalid={!!errosCampos.email} className={classeInput} />
          </Campo>

          <Campo id="telefone" rotulo="Telefone (só números, com DDD)" erro={errosCampos.telefone}>
            <input id="telefone" value={telefone} onChange={(e) => { setTelefone(somenteNumeros(e.target.value)); limparErro('telefone') }}
              inputMode="numeric" placeholder="11999990000"
              aria-invalid={!!errosCampos.telefone} className={classeInput} />
          </Campo>
        </fieldset>

        <div className="mt-6 grid gap-4 sm:grid-cols-2">
          <fieldset>
            <legend className="font-semibold">Forma de pagamento</legend>
            <div className="mt-2 flex gap-4">
              {(['Pix', 'Boleto'] as FormaPagamento[]).map((forma) => (
                <label key={forma} className="flex items-center gap-2">
                  <input type="radio" name="formaPagamento" value={forma} checked={formaPagamento === forma}
                    onChange={() => setFormaPagamento(forma)} className="accent-teal-600" />
                  {forma}
                </label>
              ))}
            </div>
          </fieldset>

          <div>
            <label htmlFor="parcelas" className="font-semibold">Número de parcelas</label>
            <select id="parcelas" value={numeroParcelas} onChange={(e) => setNumeroParcelas(Number(e.target.value))}
              className={classeInput}>
              {Array.from({ length: 12 }, (_, i) => i + 1).map((n) => (
                <option key={n} value={n}>{n}x</option>
              ))}
            </select>
          </div>
        </div>

        {/* Simulação vinda da API */}
        <div className="mt-6 rounded-md bg-slate-50 p-4 dark:bg-slate-900">
          <p className="font-semibold">Simulação</p>
          {carregandoSimulacao && <p className="mt-2 text-slate-500 dark:text-slate-400">Carregando simulação...</p>}
          {erroSimulacao && <p role="alert" className="mt-2 text-red-600 dark:text-red-400">{erroSimulacao}</p>}
          {simulacao && (
            <>
              <p data-testid="resumo-simulacao" className="mt-2 text-lg font-bold text-teal-600 dark:text-teal-400">
                {resumoParcelas(simulacao.parcelas.map((p) => p.valorCentavos))}
              </p>
              <ul className="mt-2 max-h-40 overflow-y-auto text-sm text-slate-500 dark:text-slate-400">
                {simulacao.parcelas.map((p) => (
                  <li key={p.numero} className="flex justify-between border-b border-slate-200 py-1 last:border-0 dark:border-slate-700">
                    <span>{p.numero}ª parcela · vence em {formatarData(p.vencimento)}</span>
                    <span>{formatarMoeda(p.valorCentavos)}</span>
                  </li>
                ))}
              </ul>
            </>
          )}
        </div>

        {erroEnvio && (
          <p role="alert" className="mt-4 text-red-600 dark:text-red-400">
            Não foi possível concluir a compra: {erroEnvio}
          </p>
        )}

        <div className="mt-6 flex justify-end gap-3">
          <button type="button" onClick={fechar} disabled={enviando}
            className="rounded-md border border-slate-200 px-4 py-2 text-slate-500 hover:text-slate-900 disabled:opacity-50 dark:border-slate-700 dark:text-slate-400 dark:hover:text-slate-200">
            Cancelar
          </button>
          <button type="submit" disabled={enviando}
            className="rounded-md bg-teal-600 px-6 py-2 font-semibold text-white hover:bg-teal-700 disabled:cursor-not-allowed disabled:opacity-50 dark:bg-teal-500 dark:hover:bg-teal-400">
            {enviando ? 'Enviando...' : 'Confirmar'}
          </button>
        </div>
      </form>
    </Modal>
  )
}

// Rótulo + campo + mensagem de erro.
function Campo({ id, rotulo, erro, children }: { id: string; rotulo: string; erro?: string; children: ReactNode }) {
  return (
    <div>
      <label htmlFor={id} className="text-sm text-slate-500 dark:text-slate-400">{rotulo}</label>
      {children}
      {erro && <p className="mt-1 text-sm text-red-600 dark:text-red-400">{erro}</p>}
    </div>
  )
}

// "(12) 99999-0000" → "12999990000" (no máximo 11 números: CPF e celular com DDD).
function somenteNumeros(texto: string): string {
  return texto.replace(/\D/g, '').slice(0, 11)
}

// Texto curto das parcelas. A 1ª pode ser maior (recebe a sobra da divisão):
// [12000 x10]           → "10x de R$ 120,00"
// [12816, 12814 x6]     → "1x de R$ 128,16 + 6x de R$ 128,14"
function resumoParcelas(valores: number[]): string {
  const primeira = valores[0]
  const demais = valores[valores.length - 1]

  if (valores.length === 1) {
    return `1x de ${formatarMoeda(primeira)} (à vista)`
  }
  if (primeira === demais) {
    return `${valores.length}x de ${formatarMoeda(primeira)}`
  }
  return `1x de ${formatarMoeda(primeira)} + ${valores.length - 1}x de ${formatarMoeda(demais)}`
}
