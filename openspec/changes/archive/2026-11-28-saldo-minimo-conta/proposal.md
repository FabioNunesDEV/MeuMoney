## Why

O saldo mínimo da Corrente e da Poupança já é gravado, mas não serve para nada além de ser exibido no
cadastro. Na Corrente, ele é o limite do cheque especial: o usuário quer ser avisado quando um
lançamento passa do limite (e não a cada vez que o saldo fica negativo dentro dele) e quer ver quanto
ainda tem disponível.

Último dos três changes da conta Corrente: A (abertura) e B (movimentação) já estão na `main`.

## What Changes

- **Aviso pelo saldo mínimo**: com saldo mínimo informado, o pop-up de confirmação aparece quando o
  saldo final ficaria abaixo dele. O mínimo substitui o zero como referência: ficar negativo dentro do
  limite não avisa. O aviso continua sem bloquear (Confirmar grava). Sem saldo mínimo, nada muda: o
  aviso continua sendo o de saldo negativo.
- **Limite e disponível** (disponível = saldo − saldo mínimo) nos Detalhes, no rodapé da Movimentação e
  nas contas favoritas do Início. O saldo mínimo negativo aparece como "Limite" com valor positivo; o
  positivo ou zero, como "Saldo mínimo".
- O pop-up passa a dizer "Saldo abaixo do mínimo" e mostra o mínimo quando é ele a referência.
- **BREAKING** (API): no resultado da gravação, `saldosNegativos` passa a `avisos`, e cada aviso traz o
  saldo mínimo, quando houver. Só as telas do aplicativo usam a API.

## Capabilities

### New Capabilities

(nenhuma)

### Modified Capabilities

- `lancamentos`: a confirmação de saldo negativo passa a ser a confirmação de saldo, com o saldo
  mínimo como referência quando informado.
- `contas`: o saldo mínimo deixa de ser só exibido; entram o limite e o disponível.
- `painel-inicial`: as contas favoritas mostram o limite e o disponível.

## Impact

- **Money.Domain**: `Conta.ReferenciaSaldo` (saldo mínimo ou zero).
- **Money.Services**: `LancamentoServico.VerificarSaldos` usa a referência; `SaldoNegativoDto` vira
  `AvisoSaldoDto` (com `SaldoMinimo`) e `ResultadoLancamentoDto.SaldosNegativos` vira `Avisos`;
  `ContaDto` ganha `Disponivel`.
- **Money.Web**: pop-up de confirmação, rodapé da `ContaPagina`, `DetalhesConta`, `Inicio`, e um
  componente comum para "Limite/Saldo mínimo · Disponível"; `api.ts`.
- **Banco**: nenhuma migration.
- **Testes**: Domain, Services, Api e telas.
