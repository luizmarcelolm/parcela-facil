import { expect, test } from '@playwright/test'

// Fluxo completo, como um usuário faria:
// Cursos → comprar em 3x no Pix → Compras → buscar o aluno → pagar a 1ª parcela → ver "Paga".
//
// Atenção: usa a API e o banco reais, então cada execução cria uma compra de verdade.
// O CPF é gerado a partir do horário para cada execução ter um aluno novo.
test('compra em 3x no Pix e pagamento da 1ª parcela', async ({ page }) => {
  const cpf = String(Date.now()).slice(-11) // 11 números diferentes a cada execução
  const nome = 'Teste Playwright'

  await page.goto('/')

  // 1. Aba Cursos → abre o modal de compra do primeiro curso
  await page.getByRole('button', { name: 'Cursos', exact: true }).click()
  await page.getByRole('button', { name: /Marketing Digital/ }).click()
  const modalCompra = page.getByRole('dialog')
  await expect(modalCompra).toBeVisible()

  // 2. Preenche o aluno, escolhe Pix e 3 parcelas
  await modalCompra.getByLabel('Nome').fill(nome)
  await modalCompra.getByLabel('CPF (só números)').fill(cpf)
  await modalCompra.getByLabel('E-mail').fill(`teste.${cpf}@email.com`)
  await modalCompra.getByLabel('Telefone (só números, com DDD)').fill('11900000000')
  await modalCompra.getByLabel('Pix').check()
  await modalCompra.getByLabel('Número de parcelas').selectOption('3')
  // A simulação vinda da API lista as 3 parcelas.
  await expect(modalCompra.getByRole('listitem')).toHaveCount(3)

  // 3. Confirma a compra
  await modalCompra.getByRole('button', { name: 'Confirmar' }).click()
  await expect(modalCompra.getByText('Compra realizada!')).toBeVisible()
  await modalCompra.getByRole('button', { name: 'Fechar' }).last().click()
  await expect(modalCompra).toBeHidden()

  // 4. Aba Compras → busca o aluno pelo CPF e abre as compras dele
  await page.getByRole('button', { name: 'Compras', exact: true }).click()
  await page.getByPlaceholder('Buscar por nome, CPF, e-mail ou telefone').fill(cpf)
  await page.getByRole('button', { name: new RegExp(cpf) }).click()
  const modalAluno = page.getByRole('dialog')
  await expect(modalAluno.getByRole('heading', { name: nome })).toBeVisible()
  await expect(modalAluno.getByText('Marketing Digital')).toBeVisible()

  // 5. 1ª parcela: começa Pendente → Marcar como paga → fica Paga
  const primeiraParcela = modalAluno.getByRole('listitem').filter({ hasText: /^1ª/ })
  await expect(primeiraParcela.getByText('Pendente', { exact: true })).toBeVisible()
  await primeiraParcela.getByRole('button', { name: 'Marcar como paga' }).click()

  await expect(primeiraParcela.getByText('Paga', { exact: true })).toBeVisible()
  await expect(primeiraParcela.getByRole('button', { name: 'Marcar como paga' })).toHaveCount(0)
  // As outras duas continuam pendentes.
  await expect(modalAluno.getByText('Pendente', { exact: true })).toHaveCount(2)
})
