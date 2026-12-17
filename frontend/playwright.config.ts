import { defineConfig, devices } from '@playwright/test'

// Configuração dos testes ponta a ponta (E2E).
// Rodar com: npx playwright test   (dentro da pasta frontend)
export default defineConfig({
  testDir: './e2e',
  // Os testes usam a API e o banco reais: rodam um de cada vez.
  fullyParallel: false,
  workers: 1,
  reporter: 'list',
  use: {
    baseURL: 'http://localhost:5173',
    // Em caso de falha, guarda print e rastro (abrir com: npx playwright show-trace <arquivo>).
    screenshot: 'only-on-failure',
    trace: 'retain-on-failure',
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],

  // Sobe a API e o front antes dos testes (se já estiverem rodando, reaproveita).
  // "name" vira o prefixo das linhas no terminal e "stdout: 'pipe'" mostra a saída
  // de cada servidor enquanto ele liga (sem isso, o Playwright esconde essa saída).
  // Se o servidor já estiver rodando, ele é reaproveitado e não aparece nada dele.
  webServer: [
    {
      name: 'API',
      command: 'dotnet run --project ../backend/ParcelaFacil.Api',
      url: 'http://localhost:5000/api/health',
      stdout: 'pipe',
      // Só durante o teste: esconde o SQL que o Entity Framework registra (nível info).
      env: { 'Logging__LogLevel__Microsoft.EntityFrameworkCore': 'Warning' },
      reuseExistingServer: true,
      timeout: 120_000,
    },
    {
      name: 'Front',
      command: 'npm run dev',
      url: 'http://localhost:5173',
      stdout: 'pipe',
      reuseExistingServer: true,
      timeout: 60_000,
    },
  ],
})
