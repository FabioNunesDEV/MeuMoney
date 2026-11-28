## MODIFIED Requirements

### Requirement: Página da conta
Abrir uma conta (duplo clique ou Enter no gerenciador, clique numa favorita do Início ou escolha no
menu "Contas") SHALL levar à página da conta, que tem:
- os comandos de editar, favoritar e encerrar ou reabrir; Editar MUST levar à visão Detalhes com o
  foco no primeiro campo editável;
- no painel, as visões e o menu "Contas", que lista as contas abertas para ir direto a outra, com o
  gerenciador no topo e as encerradas num submenu;
- o caminho de volta ao gerenciador.

As visões são Movimentação, Detalhes e Histórico:
- **Movimentação:** as contas com movimentação (Dinheiro e Corrente) MUST abrir nesta visão; nos
  demais tipos, ela MUST aparecer desativada, com a dica "Em breve", e a página abre em Detalhes.
- **Detalhes:** o formulário do cadastro da conta, em todos os tipos. Os campos são editáveis:
  nome, instituição, grupo, número da conta, moeda, saldo inicial (exceto no investimento), saldo
  mínimo (só Corrente e Poupança), conta caixa (só no investimento), abreviação, comentário e
  favorita. O tipo, o saldo atual e a situação (aberta ou encerrada) ficam só para leitura.
  - Salvar e Desfazer MUST ficar desativados enquanto nada for alterado.
  - Salvar grava as alterações com as regras de "Editar conta" e confirma com um aviso
    passageiro. Recusa MUST aparecer dentro do formulário, que mantém os dados digitados.
  - Desfazer volta os campos aos valores gravados.
  - Alteração não salva é descartada ao trocar de visão ou de conta.
- **Histórico:** nas contas com movimentação, o gráfico do saldo no tempo; nos demais tipos, MUST
  aparecer desativado, com a dica "Em breve".

#### Scenario: Abrir a conta
- **WHEN** o usuário dá duplo clique numa conta Dinheiro do gerenciador
- **THEN** a página da conta abre na Movimentação, com o saldo dela no rodapé

#### Scenario: Abrir a conta Corrente
- **WHEN** o usuário dá duplo clique numa conta Corrente do gerenciador
- **THEN** a página abre na Movimentação, com o Histórico disponível

#### Scenario: Abrir conta de outro tipo
- **WHEN** o usuário dá duplo clique numa conta Poupança
- **THEN** a página abre em Detalhes, com a Movimentação e o Histórico desativados e a dica "Em breve"

#### Scenario: Ir para outra conta pelo menu Contas
- **WHEN** o usuário está na página da "Carteira" e escolhe "Cofre" no menu "Contas"
- **THEN** a página da conta "Cofre" é exibida

#### Scenario: Voltar ao gerenciador
- **WHEN** o usuário escolhe "Gerenciador de contas" na página da conta
- **THEN** o gerenciador de contas é exibido

#### Scenario: Histórico da conta Dinheiro
- **WHEN** o usuário escolhe Histórico na página de uma conta Dinheiro
- **THEN** a página mostra o gráfico do saldo da conta no tempo

#### Scenario: Editar leva aos Detalhes
- **WHEN** o usuário está na Movimentação de uma conta Dinheiro e escolhe Editar na faixa de título
- **THEN** a visão Detalhes é exibida, com o foco no campo Nome

#### Scenario: Salvar nos Detalhes
- **WHEN** o usuário altera o nome da conta nos Detalhes para um nome válido e único e escolhe Salvar
- **THEN** o título da página passa a exibir o novo nome, o sistema confirma a alteração e Salvar volta a ficar desativado

#### Scenario: Recusa nos Detalhes
- **WHEN** o usuário apaga o nome da conta nos Detalhes e escolhe Salvar
- **THEN** a mensagem de nome obrigatório aparece no formulário, que continua com os dados digitados

#### Scenario: Desfazer nos Detalhes
- **WHEN** o usuário altera o comentário nos Detalhes e escolhe Desfazer
- **THEN** o comentário volta ao valor gravado e Salvar e Desfazer ficam desativados
