## MODIFIED Requirements

### Requirement: Gráfico do saldo no tempo
A visão Histórico das contas com movimentação (Dinheiro e Corrente) SHALL mostrar o gráfico
"Movimentação do saldo", com o período indicado sob o título ("dd/MM/yyyy até dd/MM/yyyy"). O gráfico
é uma linha em degrau:
- o saldo fica constante entre um dia e outro e muda no dia de cada lançamento;
- o valor de cada dia é o saldo da conta ao fim daquele dia: saldo inicial mais os lançamentos não
  nulos até ele, o mesmo da coluna Saldo da Movimentação;
- o eixo vertical mostra o saldo na moeda da conta, e o horizontal, as datas no formato dd/MM.

Passar o mouse ou o foco sobre o gráfico SHALL mostrar a data e o saldo do ponto. Quando o saldo
ficar negativo em algum momento do período, uma linha de referência MUST marcar o zero.

#### Scenario: Degraus nos dias dos lançamentos
- **WHEN** a conta tem saldo inicial 100,00, um gasto de 30,00 no dia 10 e um recebimento de 50,00 no dia 15, e o período vai do dia 1 ao dia 20
- **THEN** o gráfico fica em 100,00 do dia 1 ao 9, em 70,00 do dia 10 ao 14 e em 120,00 do dia 15 ao 20

#### Scenario: Histórico da Corrente
- **WHEN** a conta Corrente tem saldo inicial 0,00, um depósito de 1.000,00 no dia 5 e um cheque de 300,00 no dia 8
- **THEN** o gráfico fica em 1.000,00 a partir do dia 5 e em 700,00 a partir do dia 8

#### Scenario: Lançamento nulo não muda o gráfico
- **WHEN** um gasto de 30,00 é marcado como Nulo
- **THEN** o gráfico não tem o degrau desse gasto

#### Scenario: Saldo negativo
- **WHEN** o saldo da conta fica em (R$ 20,00) em algum dia do período
- **THEN** o gráfico desce abaixo da linha do zero, que aparece marcada
