## Why

A conta Corrente já se abre com número e saldo mínimo (change A), mas a Movimentação e o Histórico
dela ainda aparecem como "Em breve". A Movimentação foi feita só para a Dinheiro, com as abas fixas
Gasto, Recebimento e Transferência. A Corrente do Money 99 tem outras abas (Cheque, Depósito,
Transferência, Retirada), um número por lançamento com sequência própria por operação e a separação
entre o que já aconteceu e o que está agendado para depois de hoje.

Este é o segundo de três changes da Corrente: A (abertura, feito), B (este) e C (aviso e exibição do
saldo mínimo).

## What Changes

- **Operações por tipo de conta**: todo lançamento tem um de três sentidos (saída, entrada,
  transferência), e cada tipo de conta tem as suas operações nomeadas, que viram as abas do formulário:
  - Dinheiro: Gasto, Recebimento, Transferência (como hoje);
  - Corrente: Cheque, Depósito, Transferência, Retirada.

  A "Ret. em dinheiro" do Money 99 fica fora: a Transferência para uma conta Dinheiro faz o mesmo.
  Uma única Movimentação e um único formulário servem aos dois tipos, guiados pelas operações que a
  API informa.
- **Número do lançamento**: campo opcional nas operações que o têm (Cheque, Depósito, Retirada e
  Transferência da Corrente).
  - No Novo, vem sugerido a partir do último número da mesma operação na mesma conta, com o final
    numérico somado de 1 (CHK01 → CHK02).
  - A grade ganha a coluna "Núm." nos tipos que têm número.
- **Rótulos por tipo**: as colunas de valor são Gastar/Receber na Dinheiro e Pagamento/Depósito na
  Corrente. O favorecido se chama "Pagar a" nas saídas e na transferência e "De" nas entradas, nos
  dois tipos.
- **Movimentação e Histórico liberados na Corrente**. A Corrente abre na Movimentação, como a
  Dinheiro.
- **Transferência e Mover para conta entre Dinheiro e Corrente** abertas, na mesma moeda. Movido para
  um tipo que não tem a operação, o lançamento vira a operação principal do mesmo sentido no destino
  (Cheque → Gasto; Gasto → Retirada) e mantém o número.
- **Lançamentos futuros**: uma linha grossa separa os lançamentos até hoje dos com data depois de
  hoje, e o rodapé mostra o "Saldo de hoje" além do saldo final, nas duas contas.
- **BREAKING** (API): o formulário passa a enviar a operação no lugar da natureza
  (`natureza` → `operacao`), mais o número. Só as telas do próprio aplicativo usam a API.
- Migration: colunas `Operacao` e `Numero` em `Lancamentos`. A `Operacao` dos lançamentos que já
  existem é preenchida a partir do tipo.

## Capabilities

### New Capabilities

(nenhuma)

### Modified Capabilities

- `lancamentos`:
  - a Movimentação e a transferência deixam de ser só da Dinheiro;
  - as abas passam a ser as operações do tipo da conta;
  - entram o número do lançamento e os lançamentos futuros com o saldo de hoje;
  - validação e Mover para conta mudam.
- `contas`: a página da conta Corrente passa a ter Movimentação e Histórico; corrige-se a lista de
  tipos com saldo mínimo nos Detalhes, que ficou desatualizada no change A.
- `historico-saldo`: o gráfico vale para a Corrente também.

## Impact

- **Money.Domain**:
  - `OperacaoLancamento` e `SentidoLancamento`;
  - operações por tipo em `TipoContaExtensoes` (`Operacoes`, `OperacaoPrincipal`, `TemMovimentacao`);
  - em `Lancamento`: `Operacao`, `Numero`, a criação por operação e a conversão ao mover;
  - a regra do próximo número.
- **Money.Services**:
  - `LancamentoServico`: opções com as operações, os rótulos e o próximo número, o saldo de hoje e as
    contas compatíveis por capacidade;
  - DTOs de lançamento;
  - `NaturezaLancamento` sai.
- **Money.Api**: a rota da movimentação recebe `hoje`.
- **Money.Data / Money.Data.Sqlite**: mapeamento das colunas novas e a migration
  `AdicionarOperacaoENumero` (a revisar).
- **Money.Web**: `Movimentacao`, `FormularioLancamento`, `useFormularioLancamento`, `ContaPagina`,
  `api.ts`.
- **Testes**: Domain, Services, Data, Api e telas (Corrente com cheque numerado, depósito,
  transferência para Dinheiro e lançamento futuro).
