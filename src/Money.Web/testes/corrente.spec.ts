import type { Page } from '@playwright/test';
import { enderecoDoAplicativo, expect, test } from './janela';

// As contas nascem pela API: o assunto aqui é a Movimentação da Corrente.
async function criarConta(janela: Page, tipo: 'Corrente' | 'Dinheiro', nome: string, saldo: number) {
  const resposta = await fetch(`${enderecoDoAplicativo(janela)}/api/contas`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ tipo, nome, saldoInformado: saldo }),
  });
  expect(resposta.ok).toBe(true);
}

async function abrirConta(janela: Page, nome: string) {
  await janela.getByRole('navigation', { name: 'Módulos' }).getByRole('button', { name: 'Contas', exact: true }).click();
  await janela.getByRole('main').getByRole('listitem').filter({ hasText: nome }).dblclick();
  await expect(janela.getByRole('heading', { name: nome })).toBeVisible();
}

// Data local daqui a alguns dias, no formato do campo de data (yyyy-MM-dd).
function diaDaqui(dias: number): string {
  const d = new Date();
  d.setDate(d.getDate() + dias);
  const doisDigitos = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${doisDigitos(d.getMonth() + 1)}-${doisDigitos(d.getDate())}`;
}

const rodape = (janela: Page) => janela.locator('footer');
const novo = (janela: Page) => janela.getByRole('button', { name: 'Novo', exact: true });
const numero = (janela: Page) => janela.getByLabel('Número', { exact: true });

test('cheque e depósito numerados, cada um com a sua sequência', async ({ janela }) => {
  await criarConta(janela, 'Corrente', 'Banco', 1000);
  await abrirConta(janela, 'Banco');

  // A Corrente abre na Movimentação, com as abas dela e Cheque escolhida.
  await expect(janela.getByRole('tab', { name: 'Cheque' })).toHaveAttribute('aria-selected', 'true');
  await expect(janela.getByRole('tablist', { name: 'Tipo de lançamento' }).getByRole('tab')).toHaveText([
    'Cheque',
    'Depósito',
    'Transferência',
    'Retirada',
  ]);
  const cabecalho = janela.getByRole('table').getByRole('row').first();
  await expect(cabecalho).toContainText('Núm.');
  await expect(cabecalho).toContainText('Pagamento');

  await novo(janela).click();
  await expect(numero(janela)).toHaveValue('');
  await numero(janela).fill('CHK01');
  await janela.getByLabel('Pagar a', { exact: true }).fill('Mercado');
  await janela.getByLabel('Categoria', { exact: true }).fill('Alimentação');
  await janela.getByLabel('Montante').fill('84,00');
  await janela.getByRole('button', { name: 'Inserir' }).click();
  await expect(janela.getByRole('table').getByRole('row').nth(1)).toContainText('CHK01');

  await novo(janela).click();
  await expect(numero(janela)).toHaveValue('CHK02');
  await janela.getByRole('button', { name: 'Cancelar' }).click();

  await janela.getByRole('tab', { name: 'Depósito' }).click();
  await novo(janela).click();
  await expect(numero(janela)).toHaveValue('');
  await numero(janela).fill('1');
  await janela.getByLabel('De', { exact: true }).fill('Salário');
  await janela.getByLabel('Categoria', { exact: true }).fill('Renda');
  await janela.getByLabel('Montante').fill('3.000,00');
  await janela.getByRole('button', { name: 'Inserir' }).click();
  await expect(novo(janela)).toBeEnabled();

  await novo(janela).click();
  await expect(numero(janela)).toHaveValue('2');
  await janela.getByRole('button', { name: 'Cancelar' }).click();
  await expect(rodape(janela)).toContainText('R$ 3.916,00');
});

test('transferência para a carteira e cheque pré-datado separado pela linha de hoje', async ({ janela }) => {
  await criarConta(janela, 'Corrente', 'Banco', 500);
  await criarConta(janela, 'Dinheiro', 'Carteira', 0);
  await abrirConta(janela, 'Banco');

  await janela.getByRole('tab', { name: 'Transferência' }).click();
  await novo(janela).click();
  await numero(janela).fill('T1');
  await janela.getByLabel('Para', { exact: true }).selectOption({ label: 'Carteira' });
  await janela.getByLabel('Montante').fill('200,00');
  await janela.getByRole('button', { name: 'Inserir' }).click();
  await expect(novo(janela)).toBeEnabled();

  await janela.getByRole('tab', { name: 'Cheque' }).click();
  await novo(janela).click();
  await janela.getByLabel('Pagar a', { exact: true }).fill('Aluguel');
  await janela.getByLabel('Categoria', { exact: true }).fill('Moradia');
  await janela.getByLabel('Montante').fill('100,00');
  await janela.locator('input[type="date"]').fill(diaDaqui(5));
  await janela.getByRole('button', { name: 'Inserir' }).click();

  const linhas = janela.getByRole('table').getByRole('row');
  await expect(linhas).toHaveCount(3);
  await expect(linhas.nth(1)).toContainText('T1');
  await expect(linhas.nth(1)).toContainText('Para: Carteira');
  // A linha grossa fica sob a transferência de hoje, antes do cheque futuro.
  await expect(linhas.nth(1)).toHaveClass(/border-b-2/);
  await expect(linhas.nth(2)).not.toHaveClass(/border-b-2/);
  await expect(rodape(janela)).toContainText('Saldo de hoje:R$ 300,00');
  await expect(rodape(janela)).toContainText('Saldo final:R$ 200,00');

  // Na carteira, o mesmo valor entra sem número, na coluna Receber.
  await abrirConta(janela, 'Carteira');
  const naCarteira = janela.getByRole('table').getByRole('row');
  await expect(naCarteira.first()).not.toContainText('Núm.');
  await expect(naCarteira.first()).toContainText('Receber');
  await expect(naCarteira.nth(1)).toContainText('De: Banco');
  await expect(naCarteira.nth(1)).not.toContainText('T1');
  await expect(rodape(janela)).toContainText('Saldo final:R$ 200,00');
});

test('cheque movido para a carteira vira gasto e não perde o número ao ser editado', async ({ janela }) => {
  await criarConta(janela, 'Corrente', 'Banco', 500);
  await criarConta(janela, 'Dinheiro', 'Carteira', 500);
  await abrirConta(janela, 'Banco');

  await novo(janela).click();
  await numero(janela).fill('CHK07');
  await janela.getByLabel('Pagar a', { exact: true }).fill('Mercado');
  await janela.getByLabel('Categoria', { exact: true }).fill('Alimentação');
  await janela.getByLabel('Montante').fill('30,00');
  await janela.getByRole('button', { name: 'Inserir' }).click();
  await expect(novo(janela)).toBeEnabled();

  await janela.getByRole('button', { name: 'Mais ações do lançamento de Mercado' }).click();
  await janela.getByRole('menuitem', { name: 'Mover para conta…' }).click();
  const popup = janela.getByRole('dialog', { name: 'Mover para conta' });
  await popup.getByRole('combobox').selectOption({ label: 'Carteira' });
  await popup.getByRole('button', { name: 'Mover' }).click();

  // Na carteira, o cheque aparece na aba Gasto; a alteração do montante não apaga o número guardado.
  await abrirConta(janela, 'Carteira');
  await janela.getByRole('table').getByRole('row').nth(1).dblclick();
  await expect(janela.getByRole('tab', { name: 'Gasto' })).toHaveAttribute('aria-selected', 'true');
  await janela.getByLabel('Montante').fill('35,00');
  await janela.getByRole('button', { name: 'Inserir' }).click();
  await expect(rodape(janela)).toContainText('R$ 465,00');

  const resposta = await fetch(`${enderecoDoAplicativo(janela)}/api/contas`);
  const { contas } = (await resposta.json()) as { contas: { id: string; nome: string }[] };
  const carteira = contas.find((c) => c.nome === 'Carteira');
  const movimentacao = (await (
    await fetch(`${enderecoDoAplicativo(janela)}/api/contas/${carteira?.id}/lancamentos?hoje=${diaDaqui(0)}`)
  ).json()) as { lancamentos: { operacao: string; numero: string | null }[] };
  expect(movimentacao.lancamentos).toEqual([expect.objectContaining({ operacao: 'Gasto', numero: 'CHK07' })]);
});
