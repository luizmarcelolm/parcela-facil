import type {
  Aluno,
  Compra,
  CriarCompra,
  Curso,
  Dashboard,
  Parcela,
  Periodo,
  Simulacao,
} from '../types/api'

// Endereço da API, vindo do .env (ex.: http://localhost:5000).
const API_URL = import.meta.env.VITE_API_URL

// Faz a chamada e devolve o JSON já convertido.
// Se a API responder erro (400, 404...), lança um Error com a mensagem dela,
// ex.: "O número de parcelas deve ser entre 1 e 12.".
async function requisicao<T>(caminho: string, opcoes?: RequestInit): Promise<T> {
  let resposta: Response
  try {
    resposta = await fetch(`${API_URL}${caminho}`, opcoes)
  } catch {
    // fetch só falha assim quando nem chegou na API (API fora do ar, sem internet, CORS).
    throw new Error('Não foi possível conectar ao servidor.')
  }

  if (!resposta.ok) {
    const corpo = await resposta.json().catch(() => null)
    throw new Error(corpo?.mensagem ?? `Erro ${resposta.status} ao comunicar com o servidor.`)
  }

  return resposta.json() as Promise<T>
}

// Endereço completo de uma imagem servida pela API (ex.: "/cursos/excel.svg").
export function urlDaImagem(caminho: string): string {
  return `${API_URL}${caminho}`
}

export function listarCursos(): Promise<Curso[]> {
  return requisicao<Curso[]>('/api/cursos')
}

export function simularCompra(cursoId: number, parcelas: number): Promise<Simulacao> {
  return requisicao<Simulacao>(`/api/compras/simulacao?cursoId=${cursoId}&parcelas=${parcelas}`)
}

export function criarCompra(dados: CriarCompra): Promise<Compra> {
  return requisicao<Compra>('/api/compras', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(dados),
  })
}

export function listarAlunos(busca: string): Promise<Aluno[]> {
  // encodeURIComponent: deixa a busca segura na URL (espaços, @, acentos...).
  return requisicao<Aluno[]>(`/api/alunos?busca=${encodeURIComponent(busca)}`)
}

export function listarComprasDoAluno(alunoId: number): Promise<Compra[]> {
  return requisicao<Compra[]>(`/api/alunos/${alunoId}/compras`)
}

export function pagarParcela(parcelaId: number): Promise<Parcela> {
  return requisicao<Parcela>(`/api/parcelas/${parcelaId}/pagar`, { method: 'PATCH' })
}

export function obterDashboard(periodo: Periodo): Promise<Dashboard> {
  return requisicao<Dashboard>(`/api/dashboard?periodo=${periodo}`)
}
