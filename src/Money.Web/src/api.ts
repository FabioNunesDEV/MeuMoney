// Tipos e chamadas da API local do MeuMoney. Os nomes espelham os DTOs de Money.Services.

export type TipoConta = 'Corrente' | 'Poupanca' | 'Dinheiro' | 'CartaoCredito' | 'Investimento' | 'Ativo' | 'Passivo';
export type ModoContaCaixa = 'Nenhuma' | 'Existente' | 'Nova';

export interface Moeda {
  codigo: string;
  nome: string;
  simbolo: string;
  casasDecimais: number;
}

export interface TipoContaInfo {
  tipo: TipoConta;
  nome: string;
  descricao: string;
  temSaldoMinimo: boolean;
  pedeNumeroNaCriacao: boolean;
}

export interface Conta {
  id: string;
  nome: string;
  tipo: TipoConta;
  nomeTipo: string;
  moeda: Moeda;
  saldo: number;
  saldoInformado: number;
  instituicaoFinanceiraId: string | null;
  nomeInstituicao: string | null;
  grupoContaId: string | null;
  nomeGrupo: string | null;
  contaCaixaId: string | null;
  nomeContaCaixa: string | null;
  favorita: boolean;
  encerrada: boolean;
  numeroConta: string | null;
  abreviacao: string | null;
  comentario: string | null;
  saldoMinimo: number | null;
  /** O saldo da conta é dívida (Cartão de crédito e Passivo). */
  representaDivida: boolean;
  /** A conta tem Movimentação e Histórico (Dinheiro e Corrente). */
  temMovimentacao: boolean;
  /** Saldo menos o saldo mínimo; nulo sem saldo mínimo. */
  disponivel: number | null;
}

export interface TotalMoeda {
  moeda: Moeda;
  total: number;
}

export interface Gerenciador {
  contas: Conta[];
  totais: TotalMoeda[];
  existemContas: boolean;
}

export interface OpcoesConta {
  tipos: TipoContaInfo[];
  moedas: Moeda[];
}

export interface Cadastro {
  id: string;
  nome: string;
  quantidadeContas: number;
}

export interface SalvarConta {
  tipo: TipoConta;
  nome: string;
  codigoMoeda: string;
  saldoInformado: number;
  nomeInstituicao: string | null;
  nomeGrupo: string | null;
  favorita: boolean;
  modoCaixa: ModoContaCaixa;
  contaCaixaId: string | null;
  nomeCaixaNova: string | null;
  saldoCaixaNova: number;
  numeroConta: string | null;
  abreviacao: string | null;
  comentario: string | null;
  saldoMinimo: number | null;
}

export type TipoLancamento = 'Gasto' | 'Recebimento' | 'TransferenciaSaida' | 'TransferenciaEntrada';
export type SituacaoLancamento = 'NaoReconciliado' | 'Compensado' | 'Reconciliado' | 'Nulo';
export type OperacaoLancamento = 'Gasto' | 'Recebimento' | 'Transferencia' | 'Cheque' | 'Deposito' | 'Retirada';
export type SentidoLancamento = 'Saida' | 'Entrada' | 'Transferencia';

/** Operação oferecida como aba do formulário, com os textos e o número sugerido. */
export interface OperacaoInfo {
  operacao: OperacaoLancamento;
  rotulo: string;
  sentido: SentidoLancamento;
  temNumero: boolean;
  rotuloFavorecido: string;
  proximoNumero: string | null;
}

export interface Lancamento {
  id: string;
  contaId: string;
  operacao: OperacaoLancamento;
  tipo: TipoLancamento;
  numero: string | null;
  /** Data no formato yyyy-MM-dd. */
  data: string;
  valor: number;
  situacao: SituacaoLancamento;
  nomeFavorecido: string;
  nomeCategoria: string | null;
  nomeSubcategoria: string | null;
  memo: string | null;
  outraContaId: string | null;
  nomeOutraConta: string | null;
  saldoApos: number;
}

export interface Movimentacao {
  contaId: string;
  saldoInicial: number;
  lancamentos: Lancamento[];
  /** Saldo com os lançamentos até hoje, sem os futuros. */
  saldoHoje: number;
  saldoFinal: number;
}

export interface OpcoesLancamento {
  favorecidos: { nome: string; ultimaCategoria: string | null; ultimaSubcategoria: string | null; ultimoValor: number | null }[];
  categorias: { nome: string; subcategorias: string[] }[];
  contas: { id: string; nome: string }[];
  /** Operações do tipo da conta, na ordem das abas. */
  operacoes: OperacaoInfo[];
  rotuloSaida: string;
  rotuloEntrada: string;
}

export interface SalvarLancamento {
  operacao: OperacaoLancamento;
  contaId: string;
  contaDestinoId: string | null;
  data: string;
  valor: number;
  nomeFavorecido: string | null;
  nomeCategoria: string | null;
  nomeSubcategoria: string | null;
  memo: string | null;
  numero: string | null;
  /** Conta da página: na transferência, o número fica só na ponta dela. */
  contaPaginaId: string;
  confirmarSaldo: boolean;
}

/** Conta que ficaria abaixo da referência: o saldo mínimo (quando `saldoMinimo` vem preenchido) ou zero. */
export interface AvisoSaldo {
  contaId: string;
  nomeConta: string;
  saldoFinal: number;
  saldoMinimo: number | null;
  moeda: Moeda;
}

export interface ResultadoLancamento {
  gravado: boolean;
  avisos: AvisoSaldo[];
}

export interface HistoricoSaldo {
  contaId: string;
  de: string;
  ate: string;
  pontos: { data: string; saldo: number }[];
  saldoInicioPeriodo: number;
  maior: number;
  menor: number;
  final: number;
  temLancamentos: boolean;
}

/** Erro de regra de negócio devolvido pela API; a mensagem vai ao usuário como está. */
export class ErroRegra extends Error {}

async function chamar<T>(metodo: string, caminho: string, corpo?: unknown): Promise<T> {
  const resposta = await fetch(`/api${caminho}`, {
    method: metodo,
    headers: corpo === undefined ? undefined : { 'Content-Type': 'application/json' },
    body: corpo === undefined ? undefined : JSON.stringify(corpo),
  });
  if (resposta.status === 400) {
    const erro = (await resposta.json()) as { mensagem?: string };
    throw new ErroRegra(erro.mensagem ?? 'Não foi possível concluir.');
  }

  if (!resposta.ok) {
    throw new Error(`Falha na chamada ${metodo} ${caminho}: ${resposta.status}`);
  }

  const texto = await resposta.text();
  return (texto ? JSON.parse(texto) : undefined) as T;
}

export type TipoCadastro = 'instituicoes' | 'grupos';

export const api = {
  gerenciador: (encerradas: boolean) => chamar<Gerenciador>('GET', `/contas?encerradas=${encerradas}`),
  conta: (id: string) => chamar<Conta>('GET', `/contas/${id}`),
  opcoes: () => chamar<OpcoesConta>('GET', '/contas/opcoes'),
  caixas: (moeda: string) => chamar<Conta[]>('GET', `/contas/caixas?moeda=${moeda}`),
  /** Confere se o nome pode ser usado numa conta nova; lança `ErroRegra` com o motivo se não puder. */
  conferirNomeConta: (nome: string) => chamar<void>('GET', `/contas/nome-disponivel?nome=${encodeURIComponent(nome)}`),
  criarConta: (dados: SalvarConta) => chamar<Conta>('POST', '/contas', dados),
  atualizarConta: (id: string, dados: SalvarConta) => chamar<Conta>('PUT', `/contas/${id}`, dados),
  definirFavorita: (id: string, favorita: boolean) => chamar<void>('PUT', `/contas/${id}/favorita`, { favorita }),
  encerrarConta: (id: string) => chamar<void>('POST', `/contas/${id}/encerrar`),
  reabrirConta: (id: string) => chamar<void>('POST', `/contas/${id}/reabrir`),
  cadastros: (tipo: TipoCadastro) => chamar<Cadastro[]>('GET', `/${tipo}`),
  renomearCadastro: (tipo: TipoCadastro, id: string, nome: string) => chamar<void>('PUT', `/${tipo}/${id}`, { nome }),
  excluirCadastro: (tipo: TipoCadastro, id: string) => chamar<void>('DELETE', `/${tipo}/${id}`),
  historico: (contaId: string, de: string | null, ate: string) =>
    chamar<HistoricoSaldo>('GET', `/contas/${contaId}/historico?ate=${ate}${de ? `&de=${de}` : ''}`),
  movimentacao: (contaId: string, hoje: string) => chamar<Movimentacao>('GET', `/contas/${contaId}/lancamentos?hoje=${hoje}`),
  opcoesLancamento: (contaId: string) => chamar<OpcoesLancamento>('GET', `/lancamentos/opcoes?contaId=${contaId}`),
  criarLancamento: (dados: SalvarLancamento) => chamar<ResultadoLancamento>('POST', '/lancamentos', dados),
  alterarLancamento: (id: string, dados: SalvarLancamento) => chamar<ResultadoLancamento>('PUT', `/lancamentos/${id}`, dados),
  marcarLancamento: (id: string, situacao: SituacaoLancamento) => chamar<void>('PUT', `/lancamentos/${id}/situacao`, { situacao }),
  moverLancamento: (id: string, contaId: string) => chamar<void>('POST', `/lancamentos/${id}/mover`, { contaId }),
  excluirLancamento: (id: string) => chamar<void>('DELETE', `/lancamentos/${id}`),
};
