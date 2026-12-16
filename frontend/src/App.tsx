import { useState } from 'react'
import { Header, type Aba } from './components/Header'
import { Compras } from './pages/Compras'
import { Cursos } from './pages/Cursos'
import { Dashboard } from './pages/Dashboard'

// Componente raiz: guarda qual aba está aberta e mostra a tela correspondente.
// Abre direto no Dashboard.
function App() {
  const [abaAtual, setAbaAtual] = useState<Aba>('dashboard')

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900 dark:bg-slate-900 dark:text-slate-200">
      <Header abaAtual={abaAtual} onTrocarAba={setAbaAtual} />

      <main className="mx-auto max-w-6xl px-4 py-8">
        {abaAtual === 'dashboard' && <Dashboard />}
        {abaAtual === 'cursos' && <Cursos />}
        {abaAtual === 'compras' && <Compras />}
      </main>
    </div>
  )
}

export default App
