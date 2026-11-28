import type { Page } from '@playwright/test';
import { enderecoDoAplicativo, expect, test } from './janela';

// As contas nascem pela API: o assunto aqui é o que o Início soma.
async function criarConta(janela: Page, dados: Record<string, unknown>) {
  const resposta = await fetch(`${enderecoDoAplicativo(janela)}/api/contas`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(dados),
  });
  expect(resposta.ok).toBe(true);
}

test('dívidas do Início somam cartão e passivo, não a conta corrente negativa', async ({ janela }) => {
  await criarConta(janela, { tipo: 'CartaoCredito', nome: 'Cartão', saldoInformado: 500 });
  await criarConta(janela, { tipo: 'Corrente', nome: 'Banco', saldoInformado: -400 });

  // Recarrega o Início, que abriu antes de as contas existirem.
  await janela.getByRole('navigation', { name: 'Módulos' }).getByRole('button', { name: 'Contas', exact: true }).click();
  await janela.getByRole('navigation', { name: 'Módulos' }).getByRole('button', { name: 'Início', exact: true }).click();

  const dividas = janela.getByText('Dívidas em real brasileiro').locator('..');
  await expect(dividas).toContainText('(R$ 500,00)');
  await expect(janela.getByText('Total em real brasileiro').locator('..')).toContainText('(R$ 900,00)');
});
