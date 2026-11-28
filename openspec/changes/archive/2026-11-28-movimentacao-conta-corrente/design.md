## Context

Hoje a Movimentação é só da Dinheiro, e isso está espalhado em vários pontos:
- **Domínio:** `Conta.GarantirAceitaLancamento` recusa tipo diferente de Dinheiro.
- **Serviço:** `LancamentoServico.ObterOpcoesAsync` filtra `Tipo == Dinheiro`.
- **Telas:** `ContaPagina` libera a visão só com `tipo === 'Dinheiro'`; o formulário tem as abas
  fixas `Gasto | Recebimento | Transferencia` (`NaturezaLancamento`, em Services); a grade tem os
  rótulos Gastar/Receber fixos.

O `Lancamento` guarda o `Tipo` (`Gasto`, `Recebimento`, `TransferenciaSaida`, `TransferenciaEntrada`).
É dele que saem o efeito no saldo e as pontas da transferência. A ordem da grade é `Data` e depois
`Id`: Guid v7, portanto ordem de registro.

Datas de "hoje" já chegam do cliente no Histórico (`/historico?ate=`); não há `TimeProvider`
registrado.

## Goals / Non-Goals

**Goals:**
- Uma Movimentação, um formulário e um serviço para todos os tipos com movimentação. A diferença
  entre os tipos fica em dados (operações, rótulos), não em código com `if` de tipo.
- Acrescentar um tipo (Poupança, Cartão) depois deve ser só declarar as operações dele.

**Non-Goals:**
- "Ret. em dinheiro", "Dividir", "Calc. saldo da conta" e o "Mais" do Money 99.
- Aviso de saldo mínimo e exibição do limite (change C).
- Movimentação de Poupança, Cartão e demais tipos.

## Decisions

### 1. Operação no domínio, com o sentido derivado dela
Entram no Domain dois enums:
- `SentidoLancamento`: `Saida`, `Entrada`, `Transferencia`;
- `OperacaoLancamento`: `Gasto`, `Recebimento`, `Transferencia`, `Cheque`, `Deposito`, `Retirada`.

Uma extensão `Sentido()` diz o sentido de cada operação. O `Lancamento` ganha `Operacao` e continua
com `Tipo`, que segue dizendo o efeito no saldo e a ponta da transferência; `Tipo` passa a ser
derivado da operação na criação. `NaturezaLancamento` (Services) sai: a operação o substitui no DTO.
- *Alternativa*: um enum só, misturando operações e pontas de transferência. Recusada porque o
  sentido passaria a depender de `switch` em vários lugares, e o efeito no saldo, que hoje lê só o
  `Tipo`, mudaria.

### 2. Operações por tipo de conta em `TipoContaExtensoes`
- `Operacoes(tipo)` devolve a lista na ordem das abas: Dinheiro `[Gasto, Recebimento, Transferencia]`,
  Corrente `[Cheque, Deposito, Transferencia, Retirada]`, demais tipos vazia.
- `OperacaoPrincipal(tipo, sentido)` devolve Gasto/Recebimento na Dinheiro e Retirada/Deposito na
  Corrente; na transferência, `Transferencia`.
- `TemMovimentacao(tipo)` é `Operacoes(tipo)` não vazia. Ela substitui o teste de Dinheiro em
  `GarantirAceitaLancamento`, no filtro de contas compatíveis do serviço e na `ContaPagina` (pelo
  `ContaDto.TemMovimentacao`).

A regra de qual operação cabe em qual tipo fica no domínio, porque é ela que recusa um cheque na
Dinheiro. Os textos exibidos (rótulo da aba, "Pagar a"/"De", nomes das colunas) ficam num catálogo em
Services (`OperacoesConta`), como os nomes dos tipos já ficam em `TiposConta`.

### 3. Criação por operação
`Lancamento.Criar(conta, operacao, dados)` cria saída ou entrada:
- recusa a operação que o tipo da conta não tem e a operação de transferência (que tem fábrica
  própria);
- `CriarGasto` e `CriarRecebimento` saem, substituídas por essa fábrica.

`CriarTransferencia(de, para, dados)` continua e grava `Operacao = Transferencia` nas duas pontas.
`DadosLancamento` ganha `Numero`, validado em `Alterar` (até 20 caracteres, sem espaços nas pontas,
vazio vira nulo).

### 4. Número da transferência só na ponta da conta da página
O `SalvarLancamentoDto` ganha `ContaPaginaId`:
- **Na criação:** o serviço grava o número só na ponta cuja conta é a da página; a outra ponta fica
  sem número.
- **Na alteração:** o lançamento editado (o `id` da rota) já é a ponta da página. Ele recebe o número,
  e a outra ponta mantém o dela.

Por isso o número não entra no `Alterar` comum às duas pontas, mas num `DefinirNumero` separado.
- *Alternativa*: número nas duas pontas. Recusada: numa transferência entre duas Correntes, o número
  de uma entraria na sequência da outra.

### 5. Próximo número: regra pura no domínio, calculada no serviço
`NumeroLancamento.Proximo(string? ultimo)`, estático no Domain:
- separa os algarismos do fim, soma 1 e completa com zeros até a largura original;
- sem algarismo no fim, ou com `ultimo` nulo, devolve nulo.

`ObterOpcoesAsync` procura, para cada operação numerada do tipo, o último lançamento da conta com
número, pela ordem de `Id` (registro). O resultado vai como `ProximoNumero` em cada operação do DTO.
Depois de cada gravação a tela já recarrega as opções, então a sugestão acompanha.

### 6. Mover converte a operação
`Lancamento.MoverPara(atual, destino)`:
- mantém a operação se o tipo de destino a tiver;
- senão, troca pela `OperacaoPrincipal` do mesmo sentido no destino;
- o número fica como está.

A conta de destino precisa ter movimentação e a mesma moeda, como hoje. Como `Gasto` não tem campo de
número, o formulário guarda o número carregado e o devolve na alteração, para não apagá-lo sem querer.

### 7. Opções e movimentação levam o que a tela precisa
`OpcoesLancamentoDto` ganha:
- `Operacoes`: lista de `OperacaoDto(Operacao, Rotulo, Sentido, TemNumero, RotuloFavorecido,
  ProximoNumero)`;
- `RotuloSaida` e `RotuloEntrada`: Gastar/Receber ou Pagamento/Depósito;
- `Contas`, que passa a filtrar por `TemMovimentacao`.

`LancamentoDto` ganha `Operacao` e `Numero`. `MovimentacaoDto` ganha `SaldoHoje`. A rota
`GET /contas/{id}/lancamentos` recebe `hoje` (yyyy-MM-dd), como o Histórico recebe `ate`: a data vem
do cliente, e o serviço não lê relógio.

Na tela:
- `FormularioLancamento` desenha as abas a partir de `opcoes.operacoes`; o campo Número aparece se
  `temNumero`, e o rótulo do favorecido vem de `rotuloFavorecido`;
- a grade mostra a coluna Núm. se alguma operação do tipo tem número e põe a linha grossa
  (`border-b-2`) na última linha com `data <= hoje` quando há linha depois dela;
- a `Movimentacao` informa à `ContaPagina` os saldos (`aoCarregar`) para o rodapé mostrar "Saldo de
  hoje" e "Saldo final".

### 8. Migration `AdicionarOperacaoENumero`
É gerada com `dotnet ef migrations add` e cria duas colunas em `Lancamentos`:
- `Operacao`: texto até 20, obrigatória;
- `Numero`: texto até 20, opcional.

O `Up` gerado ganha, depois do `AddColumn`, um `UPDATE` que preenche `Operacao`: `Gasto` e
`Recebimento` copiam o `Tipo`, e `TransferenciaSaida`/`TransferenciaEntrada` viram `Transferencia`.
O usuário revisa o arquivo antes do uso.

## Risks / Trade-offs

- [O número some se um lançamento numerado for movido para a Dinheiro e editado lá] → o formulário
  guarda o número carregado e o reenvia (decisão 6), e um teste de tela cobre o caso.
- [Data de "hoje" vinda do cliente] → é o mesmo computador e o mesmo padrão do Histórico. A regra de
  qual lançamento é futuro fica no cliente só para desenhar a linha; o saldo de hoje é calculado no
  serviço.
- [Mudança de contrato da API (`natureza` → `operacao`)] → só as telas do próprio aplicativo usam a
  API, e elas mudam no mesmo change.
- [Testes de tela que contam com a Corrente abrindo em Detalhes] → eles são ajustados na tarefa de
  testes.

## Migration Plan

1. Gerar a migration, completar o `UPDATE` e mostrar ao usuário para revisão.
2. Ela roda ao iniciar o aplicativo, como as demais, e não muda nenhum saldo (o efeito continua lendo
   o `Tipo`).
3. Para voltar atrás no código, basta reverter o commit. O `Down` remove as duas colunas.
