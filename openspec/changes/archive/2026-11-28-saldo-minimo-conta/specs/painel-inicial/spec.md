## MODIFIED Requirements

### Requirement: Contas favoritas
A página Início SHALL listar as contas abertas marcadas como favoritas, com ícone do tipo, nome,
instituição e saldo na moeda da conta; nas contas com saldo mínimo, também o limite (ou saldo
mínimo) e o disponível, como no requisito "Limite e disponível" de `contas`. Acionar uma conta favorita MUST abrir a página da conta. Havendo contas mas nenhuma favorita, a página MUST orientar o usuário a marcar favoritas
em Contas.

#### Scenario: Favorita aparece no início
- **WHEN** o usuário marca uma conta como favorita e abre a página Início
- **THEN** a conta aparece na lista de favoritas com o saldo

#### Scenario: Favorita encerrada
- **WHEN** uma conta favorita é encerrada
- **THEN** ela deixa de aparecer na página Início

#### Scenario: Sem favoritas
- **WHEN** existem contas, mas nenhuma é favorita
- **THEN** a página mostra a orientação de como marcar uma conta como favorita

#### Scenario: Favorita com limite
- **WHEN** uma conta Corrente favorita tem saldo (R$ 200,00) e saldo mínimo (R$ 1.000,00)
- **THEN** a lista de favoritas mostra o saldo, "Limite R$ 1.000,00" e disponível R$ 800,00
