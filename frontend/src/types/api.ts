// Tipos iguais aos JSONs que a API devolve e recebe.
// Valores em centavos (number inteiro). Datas como texto ISO:
// "2026-08-14" (só data) ou "2026-07-14T13:00:00Z" (data e hora em UTC).

export type FormaPagamento = 'Pix' | 'Boleto'

// "Atrasada" é calculada pela API (pendente com vencimento antes de hoje).
export type StatusParcela = 'Paga' | 'Pendente' | 'Atrasada'

export type Periodo = 'dia' | 'semana' | 'mes' | 'ano'

// GET /api/cursos
export interface Curso {
  id: number
  nome: string
  descricao: string
  imagemUrl: string // caminho na API, ex.: "/cursos/excel.svg"
  precoCentavos: number
}

// GET /api/alunos
export interface Aluno {
  id: number
  nome: string
  cpf: string
  email: string
  telefone: string
  criadoEm: string
}

export interface Parcela {
  id: number
  numero: number
  valorCentavos: number
  vencimento: string
  status: StatusParcela
  dataPagamento: string | null
}

// GET /api/alunos/{id}/compras e resposta do POST /api/compras
export interface Compra {
  id: number
  cursoId: number
  cursoNome: string
  valorTotalCentavos: number
  numeroParcelas: number
  formaPagamento: FormaPagamento
  dataCompra: string
  parcelas: Parcela[]
}

// GET /api/compras/simulacao
export interface ParcelaSimulada {
  numero: number
  valorCentavos: number
  vencimento: string
}

export interface Simulacao {
  cursoId: number
  cursoNome: string
  valorTotalCentavos: number
  numeroParcelas: number
  parcelas: ParcelaSimulada[]
}

// Corpo do POST /api/compras
export interface AlunoEntrada {
  nome: string
  cpf: string
  email: string
  telefone: string
}

export interface CriarCompra {
  cursoId: number
  numeroParcelas: number
  formaPagamento: FormaPagamento
  aluno: AlunoEntrada
}

// GET /api/dashboard
export interface GraficoMes {
  mes: string // "2026-12"
  recebidoCentavos: number
  aReceberCentavos: number
}

export interface Dashboard {
  periodo: Periodo
  inicioPeriodo: string
  totalVendidoCentavos: number
  recebidoCentavos: number
  quantidadeCompras: number
  novosAlunos: number
  aReceberCentavos: number
  atrasadoCentavos: number
  grafico: GraficoMes[]
}
