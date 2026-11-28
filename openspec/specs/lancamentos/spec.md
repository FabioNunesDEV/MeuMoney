# lancamentos Specification

## Purpose
Registra o dinheiro que entra e sai das contas, como gastos, recebimentos e transferências, na
Movimentação da conta, e faz o saldo das contas refletir esses lançamentos.

## Requirements

### Requirement: Movimentação da conta
A página das contas com movimentação (Dinheiro e Corrente) SHALL ter a visão Movimentação, com estas
partes:
- **Grade:** os lançamentos da conta em ordem de data e, na mesma data, de registro, com as colunas
  Núm. (só nos tipos com operação numerada), Data (dd/MM/yyyy), Favorecido, Categoria (com a
  subcategoria, quando houver), C (situação), a coluna de saída, a de entrada e Saldo (o saldo da
  conta depois daquela linha). As colunas de saída e entrada se chamam Gastar e Receber na Dinheiro, e
  Pagamento e Depósito na Corrente.
- **Rodapé:** o saldo de hoje e o saldo final da conta (requisito "Lançamentos futuros e saldo de
  hoje").
- **Formulário:** fica abaixo da grade, com uma aba por operação do tipo da conta (requisito
  "Operações por tipo de conta").

A primeira aba do tipo MUST ser a escolhida ao entrar na Movimentação. Valores MUST aparecer na moeda
da conta. As colunas de saída e entrada MUST mostrar o montante sempre positivo e na cor normal do
texto: a coluna diz o sentido. A coluna Saldo e os saldos do rodapé seguem o formato contábil de
saldo (requisito "Moeda da conta" de `contas`): positivo em azul, negativo em vermelho entre
parênteses.

#### Scenario: Entrar na Movimentação
- **WHEN** o usuário abre uma conta Dinheiro com saldo inicial 100,00 e um gasto de 30,00 com a data de hoje
- **THEN** a grade mostra o gasto com 30,00 em Gastar e saldo 70,00 em azul, o rodapé mostra saldo de hoje e saldo final R$ 70,00 e a aba Gasto está escolhida

#### Scenario: Movimentação da Corrente
- **WHEN** o usuário abre a Movimentação de uma conta Corrente
- **THEN** a grade tem as colunas Núm., Pagamento e Depósito, e o formulário tem as abas Cheque, Depósito, Transferência e Retirada, com Cheque escolhida

#### Scenario: Conta sem lançamentos
- **WHEN** o usuário abre uma conta Dinheiro sem lançamentos
- **THEN** a grade aparece vazia com a orientação de usar Novo para registrar o primeiro lançamento, e o rodapé mostra o saldo inicial

### Requirement: Comandos do formulário de lançamento
O formulário SHALL ter os comandos Novo, Editar, Inserir e Cancelar:
- **Novo:** mostra os campos vazios da aba escolhida, com a data de hoje e, nas operações numeradas,
  o número sugerido (requisito "Número do lançamento"). Desativa Novo e ativa Inserir e Cancelar.
- **Escolher uma linha da grade:** leva o formulário à aba do lançamento e mostra os dados dele só
  para leitura, com Editar ativo.
- **Editar:** libera os campos do lançamento escolhido para alteração. Desativa Editar e ativa
  Inserir e Cancelar.
- **Inserir:** valida os campos e grava o lançamento novo ou a alteração. Gravado, oculta os campos e
  atualiza a grade e o saldo. Com os campos de um lançamento novo todos vazios (sem contar o número e
  o favorecido sugeridos), Inserir MUST NOT gravar nada e MUST voltar ao estado inicial, com Novo
  ativo. Com campo inválido, a mensagem MUST aparecer no formulário, que continua aberto com o que foi
  digitado.
- **Cancelar:** abandona a inclusão ou a alteração sem mudar nada.

Durante uma inclusão ou alteração, trocar de aba MUST valer só para um lançamento novo; na alteração,
a operação do lançamento MUST NOT mudar.

#### Scenario: Novo e Inserir
- **WHEN** o usuário clica em Novo na aba Gasto, preenche favorecido "Padaria", categoria "Alimentação", montante 12,50 e clica em Inserir
- **THEN** o gasto aparece na grade, o saldo diminui 12,50, os campos são ocultados e Novo volta a ficar ativo

#### Scenario: Inserir com campos vazios
- **WHEN** o usuário clica em Novo e em seguida em Inserir sem preencher nada
- **THEN** nada é gravado e o formulário volta ao estado inicial com Novo ativo

#### Scenario: Editar um lançamento
- **WHEN** o usuário escolhe um recebimento na grade, clica em Editar, muda o montante e clica em Inserir
- **THEN** o formulário vai para a aba Recebimento, a alteração é gravada e o saldo é recalculado

#### Scenario: Cancelar a alteração
- **WHEN** o usuário clica em Editar, muda o memo e clica em Cancelar
- **THEN** o lançamento continua como estava

### Requirement: Operações de saída e de entrada
As operações de saída SHALL diminuir o saldo da conta e as de entrada SHALL aumentá-lo, no valor do
montante. Os campos são:

| Campo | Obrigatório |
|---|---|
| Número (só nas operações numeradas) | não |
| Pagar a (na saída) ou De (na entrada): o favorecido | sim |
| Categoria | sim |
| Subcategoria | não |
| Memo | não |
| Data | sim |
| Montante | sim |

#### Scenario: Recebimento
- **WHEN** o usuário insere um recebimento de 200,00 do favorecido "Salário", categoria "Renda"
- **THEN** o lançamento aparece com 200,00 em Receber e o saldo aumenta 200,00

#### Scenario: Cheque na Corrente
- **WHEN** o usuário insere na Corrente um cheque número "CHK01" de 84,00 para "Mercado", categoria "Alimentação"
- **THEN** o lançamento aparece com "CHK01" em Núm. e 84,00 em Pagamento, e o saldo diminui 84,00

#### Scenario: Depósito na Corrente
- **WHEN** o usuário insere na Corrente um depósito de 3.000,00 de "Salário", categoria "Renda"
- **THEN** o lançamento aparece com 3.000,00 em Depósito e o saldo aumenta 3.000,00

#### Scenario: Rótulo do favorecido na entrada
- **WHEN** o usuário escolhe a aba Depósito ou a aba Recebimento
- **THEN** o campo do favorecido se chama "De"

#### Scenario: Categoria ausente
- **WHEN** o usuário tenta inserir um gasto sem categoria
- **THEN** o sistema recusa com a mensagem de que a categoria é obrigatória

### Requirement: Validação do lançamento
O sistema MUST recusar um lançamento nestes casos:
- montante zero, negativo ou com mais casas decimais do que a moeda da conta admite;
- data inválida;
- favorecido vazio;
- categoria vazia numa operação de saída ou de entrada;
- número com mais de 20 caracteres;
- operação ausente ou que o tipo da conta não tem (por exemplo, cheque numa conta Dinheiro);
- conta encerrada ou de tipo sem movimentação.

A recusa MUST vir com a mensagem do motivo. Conta encerrada MUST NOT receber lançamento novo, nem ter
lançamento alterado, movido, marcado ou excluído.

#### Scenario: Montante negativo
- **WHEN** o usuário tenta inserir um gasto com montante −10,00
- **THEN** o sistema recusa com a mensagem de que o montante deve ser maior que zero

#### Scenario: Operação de outro tipo
- **WHEN** chega à API um cheque para uma conta Dinheiro
- **THEN** o sistema recusa com a mensagem de que essa operação não existe nesse tipo de conta

#### Scenario: Operação ausente
- **WHEN** chega à API um lançamento sem a operação
- **THEN** o sistema recusa com a mensagem de que a operação deve ser informada, e nada é gravado

#### Scenario: Conta encerrada
- **WHEN** o usuário abre a Movimentação de uma conta Dinheiro encerrada
- **THEN** os lançamentos aparecem, mas Novo, Editar e as ações do menu de contexto ficam desativados

### Requirement: Favorecido, categoria e subcategoria pelo nome
Favorecido, categoria e subcategoria SHALL ser escolhidos de uma lista dos já cadastrados ou criados
ao digitar um nome novo. Os nomes seguem as regras de nome do sistema: são obrigatórios, sem espaços
nas pontas, com no máximo 100 caracteres, e a comparação não diferencia maiúsculas de minúsculas.
- Nome existente MUST ser reaproveitado, nunca duplicado.
- A subcategoria pertence à sua categoria: a lista de subcategorias MUST mostrar só as da categoria
  informada, e o mesmo nome MAY existir em categorias diferentes.
- Ao escolher um favorecido que já tem lançamento, o formulário SHALL trazer a categoria, a
  subcategoria e o montante do lançamento mais recente dele, que o usuário pode trocar.

#### Scenario: Favorecido novo
- **WHEN** o usuário digita "Feira do bairro" em "Pagar a", que ainda não existe, e insere o gasto
- **THEN** o favorecido é criado e passa a aparecer na lista dos próximos lançamentos

#### Scenario: Sugestão pelo último uso
- **WHEN** o último gasto do favorecido "Posto" foi na categoria "Carro", subcategoria "Combustível", de 150,00, e o usuário escolhe "Posto" num lançamento novo
- **THEN** categoria, subcategoria e montante são preenchidos com "Carro", "Combustível" e 150,00

#### Scenario: Subcategoria de outra categoria
- **WHEN** existem as subcategorias "Combustível" em "Carro" e "Gás" em "Casa", e o usuário escolhe a categoria "Casa"
- **THEN** a lista de subcategorias oferece "Gás" e não oferece "Combustível"

### Requirement: Transferência entre contas
A aba Transferência SHALL registrar a saída de uma conta (De) e a entrada em outra (Para), com
"Pagar a", memo, data, montante e, nos tipos com operação numerada, o número:
- De MUST vir preenchida com a conta da página e "Pagar a" com "Transferência"; o usuário pode
  trocar os dois.
- As duas contas MUST ser diferentes, abertas, de tipos com movimentação (Dinheiro ou Corrente) e da
  mesma moeda; caso contrário, o sistema MUST recusar com a mensagem do motivo.
- A transferência SHALL gerar um lançamento em cada conta: na conta De, na coluna de saída; na conta
  Para, na de entrada. A grade MUST indicar a outra conta.
- Alterar data, montante, favorecido ou memo de um lado MUST alterar o outro; excluir ou anular um
  lado MUST excluir ou anular os dois.
- O número MUST ficar só no lado da conta em que foi digitado (a conta da página).

#### Scenario: Transferir entre carteiras
- **WHEN** existem as contas Dinheiro "Carteira" com saldo 100,00 e "Cofre" com saldo 0,00, e o usuário insere na "Carteira" uma transferência de 40,00 para "Cofre"
- **THEN** "Carteira" passa a ter saldo 60,00, "Cofre" passa a ter saldo 40,00 e cada uma mostra o lançamento indicando a outra conta

#### Scenario: Saque da Corrente para a carteira
- **WHEN** o usuário insere na Corrente "Banco" uma transferência de 200,00, número "T1", para a conta Dinheiro "Carteira"
- **THEN** "Banco" mostra "T1" e 200,00 em Pagamento, "Carteira" mostra 200,00 em Receber sem número, e os dois saldos mudam

#### Scenario: Moedas diferentes
- **WHEN** o usuário tenta transferir de uma conta Dinheiro em BRL para uma conta Dinheiro em USD
- **THEN** o sistema recusa com a mensagem de que a transferência exige contas da mesma moeda

#### Scenario: Excluir transferência
- **WHEN** o usuário exclui, na "Cofre", o lançamento da transferência vinda da "Carteira"
- **THEN** o lançamento some das duas contas e os dois saldos voltam ao que eram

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

### Requirement: Situação do lançamento
Cada lançamento SHALL ter uma situação: Não reconciliado (padrão), Compensado, Reconciliado ou Nulo.
O usuário SHALL marcá-la pelo menu de contexto em "Marcar como". A coluna C MUST mostrar "C" para
compensado, "R" para reconciliado e nada para não reconciliado. Um lançamento nulo MUST continuar na
grade, identificado como anulado e com o valor riscado, e MUST NOT contar no saldo. Voltar um nulo
para outra situação MUST fazê-lo contar de novo.

Na transferência, Compensado e Reconciliado valem só para o lado marcado; Nulo vale para os dois.

#### Scenario: Marcar como compensado
- **WHEN** o usuário marca um gasto como Compensado
- **THEN** a coluna C mostra "C" e o saldo não muda

#### Scenario: Anular um gasto
- **WHEN** o usuário marca como Nulo um gasto de 30,00
- **THEN** o gasto continua na grade identificado como anulado e o saldo aumenta 30,00

### Requirement: Mover e excluir lançamento
- **Mover para conta:** o menu de contexto SHALL oferecer essa ação, que leva o lançamento para outra
  conta aberta, de tipo com movimentação e da mesma moeda, escolhida numa lista. Uma transferência
  MUST NOT ser movida para a conta do outro lado. Se o tipo da conta de destino não tiver a operação
  do lançamento, ele MUST passar à operação principal do mesmo sentido no destino (na Dinheiro, Gasto
  e Recebimento; na Corrente, Retirada e Depósito), mantendo o número.
- **Excluir:** MUST pedir confirmação no pop-up de exclusão. Confirmada, o lançamento sai da conta e
  o saldo é recalculado.

Mover e excluir MUST ser avisados na notificação passageira.

#### Scenario: Mover um gasto
- **WHEN** o usuário move um gasto de 30,00 da "Carteira" para o "Cofre"
- **THEN** o gasto sai da "Carteira" e aparece no "Cofre", e os dois saldos são recalculados

#### Scenario: Mover um cheque para a Dinheiro
- **WHEN** o usuário move o cheque "CHK03" da Corrente "Banco" para a Dinheiro "Carteira"
- **THEN** o lançamento aparece na "Carteira" como Gasto, na coluna Gastar, e guarda o número "CHK03"

#### Scenario: Mover um gasto para a Corrente
- **WHEN** o usuário move um gasto da "Carteira" para a Corrente "Banco"
- **THEN** o lançamento aparece no "Banco" como Retirada, na coluna Pagamento

#### Scenario: Excluir com confirmação
- **WHEN** o usuário escolhe Excluir num lançamento e confirma
- **THEN** o lançamento sai da grade, o saldo é recalculado e a notificação confirma a exclusão

### Requirement: Teclado e menu de contexto da grade
As linhas da grade MUST ser focáveis e navegáveis pelas setas:
- Enter na linha MUST levar o lançamento ao formulário para leitura;
- a tecla de menu ou o botão "Mais ações" MUST abrir o menu de contexto, com Editar, Ir para a
  outra conta (só na transferência), Marcar como, Mover para conta e Excluir;
- Ctrl+N MUST equivaler a Novo;
- no formulário, Enter MUST equivaler a Inserir e Esc a Cancelar.

#### Scenario: Novo pelo teclado
- **WHEN** o usuário pressiona Ctrl+N na Movimentação
- **THEN** o formulário abre um lançamento novo na aba escolhida, com o foco em "Pagar a"

#### Scenario: Ir para a outra conta
- **WHEN** o usuário escolhe "Ir para conta: Cofre" no menu de uma transferência da "Carteira"
- **THEN** a página da conta "Cofre" abre na Movimentação

### Requirement: Operações por tipo de conta
Todo lançamento SHALL ter uma operação, e cada operação pertence a um sentido: saída, entrada ou
transferência. Cada tipo de conta com movimentação SHALL ter as suas operações, que são as abas do
formulário, nesta ordem:

| Tipo | Operações (sentido) |
|---|---|
| Dinheiro | Gasto (saída), Recebimento (entrada), Transferência |
| Corrente | Cheque (saída), Depósito (entrada), Transferência, Retirada (saída) |

Em cada tipo, uma operação de saída e uma de entrada são as principais, usadas ao mover lançamentos de
outro tipo: Gasto e Recebimento na Dinheiro, Retirada e Depósito na Corrente. Os demais tipos de conta
ainda não têm movimentação.

#### Scenario: Abas da Dinheiro não mudam
- **WHEN** o usuário abre a Movimentação de uma conta Dinheiro
- **THEN** as abas são Gasto, Recebimento e Transferência, e o formulário não tem campo de número

#### Scenario: Lançamentos já existentes
- **WHEN** o aplicativo atualizado abre um banco com gastos, recebimentos e transferências feitos antes desta versão
- **THEN** cada lançamento aparece na aba da sua operação (Gasto, Recebimento ou Transferência) e os saldos não mudam

### Requirement: Número do lançamento
As operações Cheque, Depósito, Retirada e Transferência da Corrente SHALL ter o campo Número, texto
opcional de até 20 caracteres. No Novo, o número MUST vir sugerido assim:
- parte do último lançamento, por ordem de registro, da mesma operação **na mesma conta** que tenha
  número;
- se esse número termina em algarismos, a sugestão é o mesmo texto com o final somado de 1,
  mantendo os zeros à esquerda ("CHK01" → "CHK02", "chk1" → "chk2", "CHK09" → "CHK10",
  "CHK99" → "CHK100");
- se não termina em algarismo, ou se não houver lançamento anterior com número, o campo vem vazio.

Cada operação tem a sua sequência: os números de cheque não interferem nos de depósito. O usuário
pode trocar ou apagar a sugestão.

#### Scenario: Próximo cheque
- **WHEN** o último cheque da conta tem o número "CHK01" e o usuário clica em Novo na aba Cheque
- **THEN** o campo Número vem com "CHK02"

#### Scenario: Sequência independente por operação
- **WHEN** a conta tem os cheques "CHK01" e "CHK02" e o depósito "1", e o usuário clica em Novo na aba Depósito
- **THEN** o campo Número vem com "2"

#### Scenario: Primeiro lançamento da operação
- **WHEN** a conta não tem nenhuma retirada com número e o usuário clica em Novo na aba Retirada
- **THEN** o campo Número vem vazio

### Requirement: Lançamentos futuros e saldo de hoje
Na grade, os lançamentos com data depois de hoje MUST ficar separados dos demais por uma linha mais
grossa, logo abaixo do último lançamento com data até hoje. O rodapé da Movimentação SHALL mostrar o
"Saldo de hoje" (o saldo inicial mais os lançamentos não nulos com data até hoje) e o "Saldo final"
(todos os lançamentos não nulos). Sem lançamento futuro, os dois são iguais e a linha grossa não
aparece.

#### Scenario: Cheque pré-datado
- **WHEN** a conta tem saldo inicial 0,00, um depósito de 1.000,00 hoje e um cheque de 300,00 com data daqui a 5 dias
- **THEN** uma linha grossa separa o depósito do cheque, o rodapé mostra saldo de hoje R$ 1.000,00 e saldo final R$ 700,00

#### Scenario: Sem lançamento futuro
- **WHEN** todos os lançamentos da conta têm data até hoje
- **THEN** não há linha grossa e o saldo de hoje é igual ao saldo final
