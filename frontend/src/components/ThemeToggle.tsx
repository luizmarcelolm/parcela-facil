import { useState } from 'react'

// Botão que alterna entre tema claro e escuro.
// O tema é a classe "dark" no <html>; a escolha fica salva no localStorage
// (o index.html lê essa escolha ao abrir a página).
export function ThemeToggle() {
  const [escuro, setEscuro] = useState(() => document.documentElement.classList.contains('dark'))

  function alternar() {
    const novoEscuro = !escuro
    document.documentElement.classList.toggle('dark', novoEscuro)
    localStorage.setItem('tema', novoEscuro ? 'escuro' : 'claro')
    setEscuro(novoEscuro)
  }

  return (
    <button
      type="button"
      onClick={alternar}
      aria-label={escuro ? 'Mudar para o tema claro' : 'Mudar para o tema escuro'}
      className="rounded-md border border-slate-200 px-3 py-1.5 text-sm text-slate-500 hover:text-teal-600 dark:border-slate-700 dark:text-slate-400 dark:hover:text-teal-400"
    >
      {escuro ? '☀ Claro' : '☾ Escuro'}
    </button>
  )
}
