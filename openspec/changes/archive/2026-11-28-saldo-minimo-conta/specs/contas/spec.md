## MODIFIED Requirements

### Requirement: Editar conta
O sistema SHALL permitir alterar nome, instituição, grupo, saldo inicial, favorita e, no
investimento, a conta caixa, com as mesmas validações da criação. Os campos complementares também
SHALL poder ser alterados, todos opcionais:
- **Número da conta:** texto livre de até 50 caracteres;
- **Abreviação:** texto livre de até 20 caracteres;
- **Comentário:** texto livre de até 1.000 caracteres;
- **Saldo mínimo:** valor na moeda da conta, positivo, zero ou negativo, com no máximo as casas
  decimais da moeda. MUST existir só nas contas Corrente e Poupança; a conta Dinheiro MUST NOT ter
  saldo mínimo. Ele não bloqueia lançamentos: é a referência do aviso de saldo (requisito "Confirmação
  de saldo" de `lancamentos`) e do disponível (requisito "Limite e disponível").

Os textos MUST ser gravados sem os espaços das pontas; texto só com espaços é gravado como vazio.
Texto acima do limite MUST ser recusado com a mensagem que informa o limite. Dos campos
complementares, o assistente de nova conta MUST pedir só o número da conta e o saldo mínimo, nos
tipos que os têm; abreviação e comentário ficam só na edição.

O saldo mínimo que já estiver gravado numa conta Dinheiro MUST ser apagado ao atualizar o aplicativo.

O tipo MUST NOT ser alterado após a criação. A moeda MUST NOT ser alterada enquanto a conta estiver
vinculada como investimento ou como caixa, nem enquanto a conta tiver lançamentos.

#### Scenario: Renomear conta
- **WHEN** o usuário altera o nome de uma conta para um nome válido e único
- **THEN** o gerenciador passa a exibir o novo nome

#### Scenario: Moeda de conta vinculada
- **WHEN** o usuário tenta alterar a moeda de uma conta caixa vinculada a um investimento
- **THEN** o sistema recusa e indica o vínculo que impede a alteração

#### Scenario: Moeda de conta com lançamentos
- **WHEN** o usuário tenta alterar a moeda de uma conta que tem lançamentos
- **THEN** o sistema recusa com a mensagem de que a moeda não muda depois do primeiro lançamento

#### Scenario: Saldo inicial de conta com lançamentos
- **WHEN** o usuário altera o saldo inicial de uma conta Dinheiro que tem lançamentos
- **THEN** a alteração é aceita e o saldo de todas as linhas da Movimentação é recalculado

#### Scenario: Campos complementares gravados
- **WHEN** o usuário informa número "1234-5", abreviação "Princ", comentário "Uso diário" e saldo mínimo 50,00 numa conta Corrente e salva
- **THEN** ao abrir a conta de novo, os quatro valores aparecem como foram informados

#### Scenario: Saldo mínimo negativo
- **WHEN** o usuário informa saldo mínimo (R$ 500,00) numa conta Corrente
- **THEN** o sistema aceita e grava o valor negativo

#### Scenario: Saldo mínimo em tipo sem saldo mínimo
- **WHEN** um saldo mínimo é enviado para uma conta Cartão de crédito ou Dinheiro
- **THEN** o sistema recusa com a mensagem de que esse tipo de conta não tem saldo mínimo

#### Scenario: Dinheiro sem campo de saldo mínimo
- **WHEN** o usuário abre os Detalhes ou o pop-up de edição de uma conta Dinheiro
- **THEN** o campo de saldo mínimo não aparece, e salvar a conta funciona normalmente

#### Scenario: Saldo mínimo antigo da Dinheiro apagado
- **WHEN** o aplicativo atualizado abre um banco em que uma conta Dinheiro tem saldo mínimo 50,00 e uma Corrente tem saldo mínimo −500,00
- **THEN** a conta Dinheiro fica sem saldo mínimo e a Corrente mantém (R$ 500,00)

#### Scenario: Saldo mínimo com casas demais
- **WHEN** o usuário informa saldo mínimo 10,005 numa conta em real
- **THEN** o sistema recusa com a mensagem do número máximo de casas decimais da moeda

#### Scenario: Abreviação longa
- **WHEN** o usuário informa uma abreviação com 21 caracteres
- **THEN** o sistema recusa com a mensagem de que a abreviação tem no máximo 20 caracteres

#### Scenario: Pop-up do gerenciador com os campos complementares
- **WHEN** o usuário escolhe Editar numa conta no gerenciador
- **THEN** o pop-up de edição mostra também número, abreviação, comentário e, nos tipos que o têm, o saldo mínimo

## ADDED Requirements

### Requirement: Limite e disponível
Numa conta com saldo mínimo informado, o sistema SHALL mostrar o saldo mínimo e o **disponível**: o
saldo da conta (o saldo final, com todos os lançamentos não nulos) menos o saldo mínimo.
- Saldo mínimo negativo é o limite da conta (como o do cheque especial) e MUST aparecer com o rótulo
  "Limite" e o valor positivo: saldo mínimo (R$ 1.000,00) aparece como "Limite R$ 1.000,00".
- Saldo mínimo zero ou positivo MUST aparecer com o rótulo "Saldo mínimo" e o valor dele.
- O disponível MUST seguir o formato contábil de saldo (negativo em vermelho entre parênteses).

Os dois aparecem nos Detalhes da conta (junto do saldo atual), no rodapé da Movimentação (junto do
saldo de hoje e do saldo final) e nas contas favoritas do Início (requisito "Contas favoritas" de
`painel-inicial`). Conta sem saldo mínimo não mostra nenhum dos dois.

#### Scenario: Corrente com limite
- **WHEN** uma conta Corrente tem saldo (R$ 200,00) e saldo mínimo (R$ 1.000,00)
- **THEN** os Detalhes e o rodapé da Movimentação mostram "Limite R$ 1.000,00" e disponível R$ 800,00

#### Scenario: Saldo mínimo positivo
- **WHEN** uma conta Poupança tem saldo R$ 700,00 e saldo mínimo R$ 500,00
- **THEN** os Detalhes mostram "Saldo mínimo R$ 500,00" e disponível R$ 200,00

#### Scenario: Disponível negativo
- **WHEN** uma conta Corrente tem saldo (R$ 1.200,00) e saldo mínimo (R$ 1.000,00)
- **THEN** o disponível aparece como (R$ 200,00), em vermelho e negrito

#### Scenario: Conta sem saldo mínimo
- **WHEN** o usuário abre uma conta Corrente sem saldo mínimo ou uma conta Dinheiro
- **THEN** nem o limite nem o disponível aparecem
