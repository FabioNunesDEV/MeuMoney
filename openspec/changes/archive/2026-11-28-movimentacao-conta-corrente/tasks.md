## 1. Domínio

- [x] 1.1 Criar `SentidoLancamento` e `OperacaoLancamento`, com a extensão `Sentido()`. Em
  `TipoContaExtensoes`, criar `Operacoes`, `OperacaoPrincipal` e `TemMovimentacao` (decisões 1 e 2), e
  usar `TemMovimentacao` em `Conta.GarantirAceitaLancamento`, com a mensagem nova para tipo sem
  movimentação. Build sem avisos.
- [x] 1.2 Criar `NumeroLancamento.Proximo` (decisão 5). Testes passando:
  - CHK01 → CHK02;
  - chk1 → chk2;
  - CHK09 → CHK10;
  - CHK99 → CHK100;
  - 007 → 008;
  - 9 → 10;
  - sem algarismo no fim → nulo;
  - nulo → nulo.
- [x] 1.3 Em `Lancamento`:
  - acrescentar `Operacao` e `Numero` (`DadosLancamento.Numero`, até 20 caracteres, nas pontas aparado,
    vazio vira nulo);
  - `Criar(conta, operacao, dados)` no lugar de `CriarGasto`/`CriarRecebimento`;
  - `CriarTransferencia` com `Operacao = Transferencia`;
  - `DefinirNumero` separado do `Alterar` (decisão 4);
  - `MoverPara` com a conversão de operação (decisão 6).
- [x] 1.4 Testes de domínio passando:
  - adaptar `LancamentoTestes` às fábricas novas;
  - operações e principais por tipo em `TipoContaExtensoesTestes`;
  - cheque na Dinheiro recusado;
  - transferência como operação recusada em `Criar`;
  - número com 21 caracteres recusado;
  - Corrente aceita lançamento;
  - mover Cheque para a Dinheiro vira Gasto e mantém o número;
  - mover Gasto para a Corrente vira Retirada;
  - mover Transferência mantém a operação.

## 2. Persistência

- [x] 2.1 Mapear `Operacao` (texto, 20, obrigatória) e `Numero` (20, opcional) em
  `LancamentoConfiguracao`.
  - Gerar `AdicionarOperacaoENumero` com `dotnet ef migrations add` e acrescentar no `Up` o `UPDATE`
    que preenche a operação a partir do `Tipo` (decisão 8).
  - **Mostrar o arquivo ao usuário para revisão.**
- [x] 2.2 Testes em `Money.Data.Tests`, passando:
  - ida e volta de `Operacao` e `Numero`;
  - migration aplicada sobre um banco na migration anterior com um gasto, um recebimento e as duas
    pontas de uma transferência: as operações ficam Gasto, Recebimento e Transferência.

## 3. Serviço e API

- [x] 3.1 Criar o catálogo `OperacoesConta` (Services), com os rótulos das abas, do favorecido e das
  colunas por tipo. Mudar os DTOs:
  - `OperacaoDto`;
  - `OpcoesLancamentoDto` com `Operacoes`, `RotuloSaida` e `RotuloEntrada`;
  - `LancamentoDto` com `Operacao` e `Numero`;
  - `MovimentacaoDto` com `SaldoHoje`;
  - `SalvarLancamentoDto` com `Operacao`, `Numero` e `ContaPaginaId` no lugar de `Natureza`.

  Apagar `NaturezaLancamento`. `ContaDto` ganha `TemMovimentacao`.
- [x] 3.2 `LancamentoServico`:
  - criação por operação;
  - número da transferência na ponta da página (decisão 4);
  - alteração que recusa troca de operação;
  - `ObterOpcoesAsync` com operações, próximo número por operação e contas com movimentação;
  - `ObterMovimentacaoAsync(contaId, hoje)` com `SaldoHoje`.

  Testes em `LancamentoServicoTestes`, passando:
  - adaptar os existentes;
  - próximo número independente por operação e por conta;
  - transferência Corrente→Dinheiro com número só na ponta da Corrente;
  - alterar uma transferência pelo lado da Dinheiro não apaga o número da Corrente;
  - saldo de hoje sem os lançamentos futuros;
  - contas compatíveis com Dinheiro e Corrente da mesma moeda.
- [x] 3.3 API: a rota `GET /contas/{id}/lancamentos` recebe `hoje`. Testes em
  `LancamentosApiTestes`, passando:
  - adaptar os existentes (`operacao` no lugar de `natureza`);
  - cheque com número na Corrente;
  - cheque numa Dinheiro dá 400 com a mensagem;
  - opções da Corrente com as quatro operações, os rótulos e o próximo número;
  - `saldoHoje` com um lançamento futuro.

## 4. Telas

- [x] 4.1 `api.ts`: tipos `OperacaoLancamento`, `OperacaoInfo`, os campos novos dos DTOs,
  `movimentacao(id, hoje)` e `temMovimentacao` na conta. `ContaPagina`:
  - libera Movimentação e Histórico por `conta.temMovimentacao`;
  - no rodapé da Movimentação, mostra "Saldo de hoje" e "Saldo final" (saldos informados pela
    `Movimentacao` em `aoCarregar`).

  `npm run build` sem erro.
- [x] 4.2 Formulário (`useFormularioLancamento`, `FormularioLancamento`):
  - abas, rótulo do favorecido e campo Número vindos de `opcoes.operacoes`;
  - a aba inicial é a primeira operação;
  - Novo e troca de aba no Novo trazem o `proximoNumero`;
  - o número sugerido e o favorecido "Transferência" não contam como campo preenchido;
  - o número carregado é reenviado na alteração;
  - `contaPaginaId` vai no salvar.

  `npm run build` sem erro.
- [x] 4.3 Grade (`Movimentacao`):
  - coluna Núm. quando alguma operação tem número;
  - colunas de saída e entrada com `rotuloSaida` e `rotuloEntrada`;
  - linha grossa depois do último lançamento até hoje, quando há futuro;
  - texto de estado vazio e de "Mover para conta" sem citar "Dinheiro".

  `npm run build` sem erro.
- [x] 4.4 Testes de tela passando (`npm run testar`):
  - ajustar os que contam com a Corrente abrindo em Detalhes (`detalhes.spec.ts`, `contas.spec.ts`);
  - novo `corrente.spec.ts`:
    - cheque CHK01 e o Novo seguinte sugerindo CHK02;
    - depósito com sequência própria;
    - transferência da Corrente para uma Dinheiro, conferindo as duas contas;
    - cheque com data futura separado pela linha, com o saldo de hoje e o final no rodapé;
  - `lancamentos.spec.ts` da Dinheiro continua passando sem mudança de comportamento.

## 5. Fechamento

- [x] 5.1 Validação completa:
  - `dotnet build MeuMoney.slnx` sem avisos;
  - `dotnet test MeuMoney.slnx` passando;
  - `npm run testar --prefix src/Money.Web` passando.
- [x] 5.2 Abrir o aplicativo com banco temporário (`Porta=5199`) e conferir por captura, nos temas
  claro e escuro:
  - a Movimentação da Corrente (abas, Núm., Pagamento/Depósito, linha de futuros, rodapé);
  - a da Dinheiro sem mudança visual além do rodapé;
  - o Histórico da Corrente.

  Entregar ao usuário o que conferir.
