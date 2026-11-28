## 1. Domínio e serviço

- [x] 1.1 Criar `Conta.ReferenciaSaldo` (decisão 1). Teste em `ContaTestes`: zero sem saldo mínimo, o
  próprio saldo mínimo quando informado. Build sem avisos.
- [x] 1.2 Trocar `SaldoNegativoDto` por `AvisoSaldoDto` e `SaldosNegativos` por `Avisos` (decisão 2).
  `VerificarSaldos` compara com `ReferenciaSaldo`. `ContaDto` ganha `Disponivel` (decisão 4). Testes em
  `LancamentoServicoTestes` e `ContaServicoTestes`, passando:
  - dentro do limite não avisa;
  - além do limite avisa com o mínimo;
  - mínimo positivo avisa acima de zero;
  - sem mínimo segue o aviso de saldo negativo;
  - entrada não avisa;
  - disponível nulo sem mínimo e igual a saldo menos mínimo com ele.
- [x] 1.3 Testes em `LancamentosApiTestes`, passando:
  - adaptar o existente a `avisos`;
  - cheque além do limite volta sem gravar, com `saldoMinimo`;
  - confirmado, grava.

## 2. Telas

- [x] 2.1 `api.ts`: `AvisoSaldo`, `avisos` e `disponivel`. No pop-up do formulário, título e texto
  pela referência (decisão 3). `npm run build` sem erro.
- [x] 2.2 Criar `LimiteDisponivel` em `comum/ui.tsx` e usá-lo nos Detalhes, no rodapé da Movimentação
  (`ContaPagina`) e nas favoritas do Início. `npm run build` sem erro.
- [x] 2.3 Testes de tela passando (`npm run testar`):
  - em `corrente.spec.ts`, cheque dentro do limite grava sem pop-up e um além do limite mostra
    "Saldo abaixo do mínimo";
  - limite e disponível no rodapé e nos Detalhes;
  - favorita com limite no Início;
  - `lancamentos.spec.ts` (Dinheiro) segue com o pop-up "Saldo negativo".

## 3. Fechamento

- [x] 3.1 Validação completa:
  - `dotnet build MeuMoney.slnx` sem avisos;
  - `dotnet test MeuMoney.slnx` passando;
  - `npm run testar --prefix src/Money.Web` passando.
- [x] 3.2 Abrir o aplicativo com banco temporário (`Porta=5199`) e conferir por captura, nos temas
  claro e escuro:
  - o pop-up "Saldo abaixo do mínimo";
  - limite e disponível nos Detalhes, no rodapé e no Início.

  Entregar ao usuário o que conferir.
