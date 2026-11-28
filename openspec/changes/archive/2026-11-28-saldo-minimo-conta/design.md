## Context

`LancamentoServico.VerificarSaldos` lista as contas cujo saldo final ficaria negativo depois de uma
gravação, contando só as que perdem dinheiro. A lista volta em `ResultadoLancamentoDto.SaldosNegativos`
(`SaldoNegativoDto`), e o formulário mostra o pop-up "Saldo negativo" (`Confirmacao`) com Confirmar e
Cancelar. `Conta.SaldoMinimo` existe só na Corrente e na Poupança (`TemSaldoMinimo`), com sinal. O
`ContaDto` traz `Saldo` (final) e `SaldoMinimo`. O rodapé da Movimentação já mostra o saldo de hoje e o
final (`ContaPagina`, com os saldos que a `Movimentacao` informa).

## Goals / Non-Goals

**Goals:**
- Uma regra só de aviso, com a referência vinda da conta: zero ou o saldo mínimo.
- Um componente só para mostrar limite e disponível nas três telas.

**Non-Goals:**
- Bloquear lançamento (decisão do usuário: só avisar).
- Disponível pelo saldo de hoje: o disponível usa o saldo final, a mesma base do aviso.
- Totais de disponível por moeda no Início.

## Decisions

### 1. `Conta.ReferenciaSaldo` no domínio
`public decimal ReferenciaSaldo => this.SaldoMinimo ?? 0m;` A regra do aviso ("abaixo da referência")
fica no serviço, que já calcula os saldos, mas o que conta como referência é da conta. A condição em
`VerificarSaldos` passa de `Final < 0` a `Final < conta.ReferenciaSaldo`; continua valendo só para
contas que perdem dinheiro na gravação.

### 2. `AvisoSaldoDto` no lugar de `SaldoNegativoDto`
`AvisoSaldoDto(ContaId, NomeConta, SaldoFinal, SaldoMinimo, Moeda)`, e `ResultadoLancamentoDto(Gravado,
Avisos)`. O nome antigo mentiria quando o aviso vem de um mínimo positivo (saldo de R$ 400,00 não é
negativo).
- *Alternativa*: manter o nome e acrescentar o campo. Recusada pela clareza; o custo é um renome em
  poucos arquivos.

### 3. Pop-up com título e texto pela referência
Título "Saldo abaixo do mínimo" quando algum aviso tem `saldoMinimo`; senão, "Saldo negativo", como
hoje. Texto por conta: `O saldo de "X" ficará em (R$ 1.200,00), abaixo do mínimo de (R$ 1.000,00).`,
ou sem o trecho do mínimo quando não houver.

### 4. Disponível calculado no serviço, exibido por um componente comum
`ContaDto` ganha `Disponivel` (`decimal?`): `Saldo - SaldoMinimo`, nulo sem saldo mínimo. Em
`comum/ui.tsx`, `LimiteDisponivel({ saldoMinimo, disponivel, moeda })` mostra "Limite R$ 1.000,00"
(mínimo negativo, em valor positivo) ou "Saldo mínimo R$ 500,00", e "Disponível" com `ValorSaldo`.
Usado nos Detalhes (abaixo do saldo atual), no rodapé da Movimentação e em cada favorita do Início.
- No rodapé, o disponível vem da conta (`conta.disponivel`), que a página já recarrega depois de cada
  gravação (`aoMudar`).

## Risks / Trade-offs

- [Mudança de contrato da API (`saldosNegativos` → `avisos`)] → só as telas do aplicativo usam a API, e
  elas mudam no mesmo change.
- [Disponível pelo saldo final, com lançamentos futuros] → é coerente com o aviso, que também olha o
  saldo final; registrado como não objetivo mostrar o disponível de hoje.
