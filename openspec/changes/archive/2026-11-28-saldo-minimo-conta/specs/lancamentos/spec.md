## RENAMED Requirements

- FROM: `### Requirement: Confirmação de saldo negativo`
- TO: `### Requirement: Confirmação de saldo`

## MODIFIED Requirements

### Requirement: Confirmação de saldo
Ao inserir um lançamento novo ou uma alteração, se o saldo final de uma conta afetada for ficar
abaixo da referência dela, o sistema SHALL pedir confirmação num pop-up antes de gravar. A referência
é o saldo mínimo da conta, quando informado, e zero nos demais casos. O aviso nunca bloqueia:
- sem saldo mínimo, o pop-up "Saldo negativo" mostra a conta e o saldo resultante;
- com saldo mínimo, o pop-up "Saldo abaixo do mínimo" mostra a conta, o saldo resultante e o saldo
  mínimo; ficar negativo sem passar do mínimo não pede confirmação.

O pop-up tem Cancelar e Confirmar. Cancelar MUST NOT gravar nada e MUST manter o formulário como
estava. Confirmar MUST gravar normalmente. Se o saldo já estava abaixo da referência e continua
abaixo, a confirmação também MUST ser pedida, desde que o lançamento diminua o saldo.

#### Scenario: Gasto maior que o saldo
- **WHEN** a "Carteira" tem saldo 20,00 e o usuário insere um gasto de 50,00
- **THEN** aparece o pop-up informando que o saldo da "Carteira" ficará em (R$ 30,00), com Cancelar e Confirmar

#### Scenario: Cancelar a confirmação
- **WHEN** o pop-up de saldo negativo aparece e o usuário clica em Cancelar
- **THEN** nada é gravado e o formulário continua aberto com os dados digitados

#### Scenario: Confirmar
- **WHEN** o pop-up de saldo negativo aparece e o usuário clica em Confirmar
- **THEN** o gasto é gravado e a conta passa a mostrar o saldo (R$ 30,00) em vermelho e negrito

#### Scenario: Recebimento não pede confirmação
- **WHEN** a conta tem saldo −30,00 e o usuário insere um recebimento de 10,00
- **THEN** o recebimento é gravado sem pop-up

#### Scenario: Dentro do limite
- **WHEN** a Corrente "Banco" tem saldo 100,00 e saldo mínimo (R$ 1.000,00), e o usuário insere um cheque de 500,00
- **THEN** o cheque é gravado sem pop-up e o saldo fica em (R$ 400,00)

#### Scenario: Além do limite
- **WHEN** a Corrente "Banco" tem saldo (R$ 900,00) e saldo mínimo (R$ 1.000,00), e o usuário insere uma retirada de 300,00
- **THEN** aparece o pop-up "Saldo abaixo do mínimo" informando que o saldo do "Banco" ficará em (R$ 1.200,00), abaixo do mínimo de (R$ 1.000,00), com Cancelar e Confirmar

#### Scenario: Saldo mínimo positivo
- **WHEN** a Corrente tem saldo 600,00 e saldo mínimo 500,00, e o usuário insere uma retirada de 200,00
- **THEN** aparece o pop-up "Saldo abaixo do mínimo" informando que o saldo ficará em R$ 400,00
