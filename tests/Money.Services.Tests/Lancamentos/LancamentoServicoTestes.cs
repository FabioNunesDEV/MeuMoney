// <copyright file="LancamentoServicoTestes.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Money.Domain.Comum;
using Money.Domain.Contas;
using Money.Domain.Lancamentos;
using Money.Services.Lancamentos;
using Money.Services.Tests.Fakes;

namespace Money.Services.Tests.Lancamentos;

/// <summary>Testes do serviço de lançamentos.</summary>
public class LancamentoServicoTestes
{
    private static readonly DateOnly Dia = new(2026, 11, 22);

    private readonly LancamentoRepositorioFake lancamentos = new();
    private readonly RepositorioFake<Conta> contas = new();
    private readonly RepositorioFake<Favorecido> favorecidos = new();
    private readonly RepositorioFake<Categoria> categorias = new();
    private readonly RepositorioFake<Subcategoria> subcategorias = new();
    private readonly UnidadeDeTrabalhoFake unidade = new();
    private readonly Conta carteira = new(TipoConta.Dinheiro, "Carteira", "BRL", 100m);
    private readonly Conta cofre = new(TipoConta.Dinheiro, "Cofre", "BRL", 0m);
    private readonly Conta banco = new(TipoConta.Corrente, "Banco", "BRL", 0m);

    /// <summary>Inicia uma nova instância da classe <see cref="LancamentoServicoTestes"/>, com duas contas Dinheiro e uma Corrente.</summary>
    public LancamentoServicoTestes()
    {
        this.contas.Adicionar(this.carteira);
        this.contas.Adicionar(this.cofre);
        this.contas.Adicionar(this.banco);
    }

    private LancamentoServico Servico => new(
        this.lancamentos, this.contas, this.favorecidos, this.categorias, this.subcategorias, this.unidade);

    /// <summary>Gasto e recebimento entram na movimentação com o saldo linha a linha.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_GastoERecebimento_MovimentacaoComSaldoPorLinha()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 30m));
        await this.CriarAsync(Recebimento(this.carteira.Id, 50m) with { Data = Dia.AddDays(1) });

        var movimentacao = await this.Servico.ObterMovimentacaoAsync(this.carteira.Id, Dia, CancellationToken.None);

        Assert.Equal([70m, 120m], movimentacao.Lancamentos.Select(l => l.SaldoApos));
        Assert.Equal(120m, movimentacao.SaldoFinal);
        Assert.Equal("Padaria", movimentacao.Lancamentos[0].NomeFavorecido);
        Assert.Equal("Alimentação", movimentacao.Lancamentos[0].NomeCategoria);
    }

    /// <summary>Transferência gera uma linha em cada conta, indicando a outra.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_Transferencia_LinhaNasDuasContas()
    {
        await this.CriarAsync(Transferencia(this.carteira.Id, this.cofre.Id, 40m));

        var naCarteira = await this.Servico.ObterMovimentacaoAsync(this.carteira.Id, Dia, CancellationToken.None);
        var noCofre = await this.Servico.ObterMovimentacaoAsync(this.cofre.Id, Dia, CancellationToken.None);

        Assert.Equal(60m, naCarteira.SaldoFinal);
        Assert.Equal(40m, noCofre.SaldoFinal);
        Assert.Equal("Cofre", naCarteira.Lancamentos.Single().NomeOutraConta);
        Assert.Equal("Carteira", noCofre.Lancamentos.Single().NomeOutraConta);
        Assert.Null(naCarteira.Lancamentos.Single().NomeCategoria);
    }

    /// <summary>
    /// Uma transferência entre duas outras contas não atrapalha a movimentação da conta: cada linha
    /// indica só a conta do outro lado da sua própria transferência.
    /// </summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterMovimentacaoAsync_TransferenciaEntreOutrasContas_IndicaSoAOutraPontaDaConta()
    {
        await this.CriarAsync(Transferencia(this.carteira.Id, this.cofre.Id, 40m));
        await this.CriarAsync(Transferencia(this.banco.Id, this.carteira.Id, 10m) with { ConfirmarSaldo = true });

        var noBanco = await this.Servico.ObterMovimentacaoAsync(this.banco.Id, Dia, CancellationToken.None);

        Assert.Equal("Carteira", Assert.Single(noBanco.Lancamentos).NomeOutraConta);
    }

    /// <summary>Gasto sem categoria é recusado; subcategoria é opcional.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_CategoriaObrigatoriaSubcategoriaOpcional()
    {
        await Assert.ThrowsAsync<RegraNegocioException>(
            () => this.CriarAsync(Gasto(this.carteira.Id, 10m) with { NomeCategoria = " " }));

        await this.CriarAsync(Gasto(this.carteira.Id, 10m) with { NomeSubcategoria = null });

        Assert.Single(this.lancamentos.Itens);
        Assert.Null(this.lancamentos.Itens[0].SubcategoriaId);
    }

    /// <summary>Nomes já usados são reaproveitados, sem duplicar; subcategoria vale dentro da categoria.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_NomesRepetidos_Reaproveita()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 10m) with { NomeCategoria = "Carro", NomeSubcategoria = "Combustível" });
        await this.CriarAsync(Gasto(this.carteira.Id, 10m) with { NomeFavorecido = " padaria ", NomeCategoria = "carro", NomeSubcategoria = "combustível" });
        await this.CriarAsync(Gasto(this.carteira.Id, 10m) with { NomeCategoria = "Casa", NomeSubcategoria = "Combustível" });

        Assert.Single(this.favorecidos.Itens);
        Assert.Equal(2, this.categorias.Itens.Count);
        Assert.Equal(2, this.subcategorias.Itens.Count);
    }

    /// <summary>As opções trazem a categoria, a subcategoria e o montante do último uso do favorecido.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterOpcoesAsync_FavorecidoUsado_TrazUltimoUso()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 70m) with { NomeFavorecido = "Posto", NomeCategoria = "Carro", NomeSubcategoria = "Óleo", Data = Dia.AddDays(-5) });
        await this.CriarAsync(Gasto(this.carteira.Id, 15m) with { NomeFavorecido = "Posto", NomeCategoria = "Carro", NomeSubcategoria = "Combustível" });
        this.contas.Adicionar(new Conta(TipoConta.Dinheiro, "Dólares", "USD", 0m));
        this.contas.Adicionar(new Conta(TipoConta.Poupanca, "Reserva", "BRL", 0m));

        var opcoes = await this.Servico.ObterOpcoesAsync(this.carteira.Id, CancellationToken.None);

        var posto = opcoes.Favorecidos.Single(f => f.Nome == "Posto");
        Assert.Equal(("Carro", "Combustível", 15m), (posto.UltimaCategoria, posto.UltimaSubcategoria, posto.UltimoValor));
        Assert.Equal(["Combustível", "Óleo"], opcoes.Categorias.Single(c => c.Nome == "Carro").Subcategorias);

        // Outra moeda e tipo sem movimentação ficam de fora; a Corrente entra.
        Assert.Equal(["Banco", "Carteira", "Cofre"], opcoes.Contas.Select(c => c.Nome));
    }

    /// <summary>Alterar uma ponta da transferência altera as duas.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task AlterarAsync_Transferencia_AlteraAsDuasPontas()
    {
        await this.CriarAsync(Transferencia(this.carteira.Id, this.cofre.Id, 40m));
        var entrada = this.lancamentos.Itens.Single(l => l.Tipo == TipoLancamento.TransferenciaEntrada);

        await this.Servico.AlterarAsync(entrada.Id, Transferencia(this.carteira.Id, this.cofre.Id, 25m) with { Memo = "ajuste" }, CancellationToken.None);

        Assert.All(this.lancamentos.Itens, l => Assert.Equal((25m, "ajuste"), (l.Valor, l.Memo)));
    }

    /// <summary>A alteração não muda o tipo do lançamento.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task AlterarAsync_OutroTipo_LancaRegraNegocio()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 10m));

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => this.Servico.AlterarAsync(this.lancamentos.Itens[0].Id, Recebimento(this.carteira.Id, 10m), CancellationToken.None));
    }

    /// <summary>Excluir uma ponta exclui a transferência inteira.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ExcluirAsync_Transferencia_ExcluiAsDuasPontas()
    {
        await this.CriarAsync(Transferencia(this.carteira.Id, this.cofre.Id, 40m));

        await this.Servico.ExcluirAsync(this.lancamentos.Itens[1].Id, CancellationToken.None);

        Assert.Empty(this.lancamentos.Itens);
    }

    /// <summary>Nulo vale para as duas pontas; C e R só para a marcada; sair de Nulo tira as duas.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task MarcarAsync_Transferencia_NuloNasDuasCRSoNaMarcada()
    {
        await this.CriarAsync(Transferencia(this.carteira.Id, this.cofre.Id, 40m));
        var saida = this.lancamentos.Itens.Single(l => l.Tipo == TipoLancamento.TransferenciaSaida);
        var entrada = this.lancamentos.Itens.Single(l => l.Tipo == TipoLancamento.TransferenciaEntrada);

        await this.Servico.MarcarAsync(saida.Id, SituacaoLancamento.Compensado, CancellationToken.None);
        Assert.Equal((SituacaoLancamento.Compensado, SituacaoLancamento.NaoReconciliado), (saida.Situacao, entrada.Situacao));

        await this.Servico.MarcarAsync(saida.Id, SituacaoLancamento.Nulo, CancellationToken.None);
        Assert.Equal((SituacaoLancamento.Nulo, SituacaoLancamento.Nulo), (saida.Situacao, entrada.Situacao));

        await this.Servico.MarcarAsync(entrada.Id, SituacaoLancamento.Reconciliado, CancellationToken.None);
        Assert.Equal((SituacaoLancamento.NaoReconciliado, SituacaoLancamento.Reconciliado), (saida.Situacao, entrada.Situacao));
    }

    /// <summary>Mover leva o gasto para outra conta; a transferência não vai para o outro lado.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task MoverAsync_GastoETransferencia()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 30m));
        var gasto = this.lancamentos.Itens[0];
        await this.Servico.MoverAsync(gasto.Id, this.cofre.Id, CancellationToken.None);
        Assert.Equal(this.cofre.Id, gasto.ContaId);

        await this.CriarAsync(Transferencia(this.carteira.Id, this.cofre.Id, 10m));
        var saida = this.lancamentos.Itens.Single(l => l.Tipo == TipoLancamento.TransferenciaSaida);
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => this.Servico.MoverAsync(saida.Id, this.cofre.Id, CancellationToken.None));
        Assert.Equal("A transferência não pode ir para a conta do outro lado.", erro.Message);
    }

    /// <summary>Conta encerrada e conta que não é Dinheiro recusam lançamento.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_ContaQueNaoAceita_LancaRegraNegocio()
    {
        var corrente = new Conta(TipoConta.Corrente, "Banco", "BRL", 0m);
        this.contas.Adicionar(corrente);
        this.cofre.Encerrar();

        await Assert.ThrowsAsync<RegraNegocioException>(() => this.CriarAsync(Gasto(corrente.Id, 10m)));
        await Assert.ThrowsAsync<RegraNegocioException>(() => this.CriarAsync(Gasto(this.cofre.Id, 10m)));
        await Assert.ThrowsAsync<RegraNegocioException>(() => this.CriarAsync(Transferencia(this.carteira.Id, this.cofre.Id, 10m)));
    }

    /// <summary>Sem confirmação, gasto que deixa a conta negativa não grava e devolve o saldo resultante.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_SaldoNegativoSemConfirmacao_NaoGrava()
    {
        var resultado = await this.Servico.CriarAsync(Gasto(this.carteira.Id, 130m), CancellationToken.None);

        Assert.False(resultado.Gravado);
        var negativo = Assert.Single(resultado.Avisos);
        Assert.Equal(("Carteira", -30m, "BRL"), (negativo.NomeConta, negativo.SaldoFinal, negativo.Moeda.Codigo));
        Assert.Null(negativo.SaldoMinimo);
        Assert.Empty(this.lancamentos.Itens);
        Assert.Equal(0, this.unidade.Gravacoes);
    }

    /// <summary>Com confirmação, grava mesmo ficando negativo.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_SaldoNegativoConfirmado_Grava()
    {
        var resultado = await this.Servico.CriarAsync(Gasto(this.carteira.Id, 130m) with { ConfirmarSaldo = true }, CancellationToken.None);

        Assert.True(resultado.Gravado);
        Assert.Equal(-30m, (await this.Servico.ObterMovimentacaoAsync(this.carteira.Id, Dia, CancellationToken.None)).SaldoFinal);
    }

    /// <summary>Recebimento numa conta negativa não pede confirmação; transferência confere só a conta De.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_RecebimentoEmContaNegativa_NaoPerguntam()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 130m) with { ConfirmarSaldo = true });

        var recebimento = await this.Servico.CriarAsync(Recebimento(this.carteira.Id, 10m), CancellationToken.None);
        var transferencia = await this.Servico.CriarAsync(Transferencia(this.cofre.Id, this.carteira.Id, 5m), CancellationToken.None);

        Assert.True(recebimento.Gravado);
        Assert.False(transferencia.Gravado);
        Assert.Equal("Cofre", Assert.Single(transferencia.Avisos).NomeConta);
    }

    /// <summary>Com saldo mínimo, ficar negativo dentro do limite não pede confirmação; passar dele pede, com o mínimo no aviso.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_ComLimite_AvisaSoAlemDoMinimo()
    {
        var especial = new Conta(TipoConta.Corrente, "Especial", "BRL", 100m);
        especial.DefinirSaldoMinimo(-1000m);
        this.contas.Adicionar(especial);

        var dentro = await this.Servico.CriarAsync(Lancar(OperacaoLancamento.Cheque, especial.Id, 500m) with { ConfirmarSaldo = false }, CancellationToken.None);
        var alem = await this.Servico.CriarAsync(Lancar(OperacaoLancamento.Retirada, especial.Id, 800m) with { ConfirmarSaldo = false }, CancellationToken.None);
        var entrada = await this.Servico.CriarAsync(Lancar(OperacaoLancamento.Deposito, especial.Id, 1m) with { ConfirmarSaldo = false }, CancellationToken.None);

        Assert.True(dentro.Gravado);
        Assert.False(alem.Gravado);
        var aviso = Assert.Single(alem.Avisos);
        Assert.Equal((-1200m, -1000m), (aviso.SaldoFinal, aviso.SaldoMinimo));
        Assert.True(entrada.Gravado);
    }

    /// <summary>Saldo mínimo positivo pede confirmação mesmo com o saldo ainda positivo.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task CriarAsync_MinimoPositivo_AvisaAcimaDeZero()
    {
        var reserva = new Conta(TipoConta.Corrente, "Reserva", "BRL", 600m);
        reserva.DefinirSaldoMinimo(500m);
        this.contas.Adicionar(reserva);

        var resultado = await this.Servico.CriarAsync(Lancar(OperacaoLancamento.Retirada, reserva.Id, 200m) with { ConfirmarSaldo = false }, CancellationToken.None);

        Assert.False(resultado.Gravado);
        Assert.Equal((400m, 500m), (Assert.Single(resultado.Avisos).SaldoFinal, Assert.Single(resultado.Avisos).SaldoMinimo));
    }

    /// <summary>Alteração que aumenta o gasto além do saldo pede confirmação, sem gravar.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task AlterarAsync_SaldoNegativoSemConfirmacao_NaoGrava()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 60m));
        var gravacoes = this.unidade.Gravacoes;

        var resultado = await this.Servico.AlterarAsync(this.lancamentos.Itens[0].Id, Gasto(this.carteira.Id, 120m), CancellationToken.None);

        Assert.False(resultado.Gravado);
        Assert.Equal(-20m, Assert.Single(resultado.Avisos).SaldoFinal);
        Assert.Equal(gravacoes, this.unidade.Gravacoes);
    }

    /// <summary>O gráfico tem um degrau no dia de cada lançamento e vai até o fim do período.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterHistoricoAsync_Degraus_NosDiasDosLancamentos()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 30m) with { Data = new DateOnly(2026, 11, 10) });
        await this.CriarAsync(Recebimento(this.carteira.Id, 50m) with { Data = new DateOnly(2026, 11, 15) });

        var historico = await this.Servico.ObterHistoricoAsync(this.carteira.Id, new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 20), CancellationToken.None);

        Assert.True(historico.TemLancamentos);
        Assert.Equal(
            [(1, 100m), (10, 70m), (15, 120m), (20, 120m)],
            historico.Pontos.Select(p => (p.Data.Day, p.Saldo)));
        Assert.Equal((100m, 120m, 70m, 120m), (historico.SaldoInicioPeriodo, historico.Maior, historico.Menor, historico.Final));
    }

    /// <summary>Nulo não conta; lançamentos antes do período entram no saldo do início; vários no mesmo dia viram um ponto.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterHistoricoAsync_NuloAnterioresEMesmoDia()
    {
        await this.CriarAsync(Recebimento(this.carteira.Id, 50m) with { Data = new DateOnly(2026, 5, 1) });
        await this.CriarAsync(Gasto(this.carteira.Id, 10m) with { Data = new DateOnly(2026, 11, 10) });
        await this.CriarAsync(Gasto(this.carteira.Id, 5m) with { Data = new DateOnly(2026, 11, 10) });
        await this.CriarAsync(Gasto(this.carteira.Id, 40m) with { Data = new DateOnly(2026, 11, 12) });
        await this.Servico.MarcarAsync(this.lancamentos.Itens[^1].Id, SituacaoLancamento.Nulo, CancellationToken.None);

        var historico = await this.Servico.ObterHistoricoAsync(this.carteira.Id, new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 22), CancellationToken.None);

        Assert.Equal(
            [(1, 150m), (10, 135m), (12, 135m), (22, 135m)],
            historico.Pontos.Select(p => (p.Data.Day, p.Saldo)));
    }

    /// <summary>Lançamento futuro estende o fim; sem início, o período começa no primeiro lançamento.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterHistoricoAsync_FuturoESemInicio()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 10m) with { Data = new DateOnly(2026, 10, 5) });
        await this.CriarAsync(Gasto(this.carteira.Id, 20m) with { Data = new DateOnly(2026, 12, 2) });

        var historico = await this.Servico.ObterHistoricoAsync(this.carteira.Id, null, new DateOnly(2026, 11, 22), CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 10, 5), historico.De);
        Assert.Equal(new DateOnly(2026, 12, 2), historico.Ate);
        Assert.Equal(100m, historico.SaldoInicioPeriodo);
        Assert.Equal(70m, historico.Final);
    }

    /// <summary>Conta sem lançamento não tem gráfico.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterHistoricoAsync_SemLancamentos_SemPontos()
    {
        var historico = await this.Servico.ObterHistoricoAsync(this.cofre.Id, null, new DateOnly(2026, 11, 22), CancellationToken.None);

        Assert.False(historico.TemLancamentos);
        Assert.Empty(historico.Pontos);
    }

    /// <summary>Opções da Corrente trazem as quatro operações, os rótulos e o próximo número de cada uma, só desta conta.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterOpcoesAsync_Corrente_OperacoesComProximoNumeroPorOperacaoEConta()
    {
        var outroBanco = new Conta(TipoConta.Corrente, "Outro banco", "BRL", 0m);
        this.contas.Adicionar(outroBanco);
        await this.CriarAsync(Lancar(OperacaoLancamento.Cheque, this.banco.Id, 10m, "CHK01"));

        // A ordem de registro vem do Guid v7, que só distingue milissegundos: os cheques não podem nascer juntos.
        await Task.Delay(5);
        await this.CriarAsync(Lancar(OperacaoLancamento.Cheque, this.banco.Id, 10m, "CHK02"));
        await this.CriarAsync(Lancar(OperacaoLancamento.Deposito, this.banco.Id, 10m, "1"));
        await this.CriarAsync(Lancar(OperacaoLancamento.Cheque, outroBanco.Id, 10m, "X9"));

        var opcoes = await this.Servico.ObterOpcoesAsync(this.banco.Id, CancellationToken.None);

        Assert.Equal(
            [("Cheque", "CHK03"), ("Depósito", "2"), ("Transferência", null), ("Retirada", null)],
            opcoes.Operacoes.Select(o => (o.Rotulo, o.ProximoNumero)));
        Assert.All(opcoes.Operacoes, o => Assert.True(o.TemNumero));
        Assert.Equal("De", opcoes.Operacoes.Single(o => o.Operacao == OperacaoLancamento.Deposito).RotuloFavorecido);
        Assert.Equal(("Pagamento", "Depósito"), (opcoes.RotuloSaida, opcoes.RotuloEntrada));
        Assert.Equal(["Banco", "Carteira", "Cofre", "Outro banco"], opcoes.Contas.Select(c => c.Nome));
    }

    /// <summary>Opções da Dinheiro mantêm as três abas, sem número, com Gastar e Receber.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterOpcoesAsync_Dinheiro_TresOperacoesSemNumero()
    {
        var opcoes = await this.Servico.ObterOpcoesAsync(this.carteira.Id, CancellationToken.None);

        Assert.Equal(
            [OperacaoLancamento.Gasto, OperacaoLancamento.Recebimento, OperacaoLancamento.Transferencia],
            opcoes.Operacoes.Select(o => o.Operacao));
        Assert.All(opcoes.Operacoes, o => Assert.False(o.TemNumero));
        Assert.Equal(("Gastar", "Receber"), (opcoes.RotuloSaida, opcoes.RotuloEntrada));
    }

    /// <summary>
    /// Transferência da Corrente para a Dinheiro guarda o número só na ponta da Corrente; alterar pelo lado
    /// da Dinheiro não apaga o número da Corrente.
    /// </summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Transferencia_NumeroSoNaPontaDaPagina()
    {
        await this.CriarAsync(Transferencia(this.banco.Id, this.carteira.Id, 50m) with { Numero = "T1", ConfirmarSaldo = true });
        var pontaCarteira = this.lancamentos.Itens.Single(l => l.ContaId == this.carteira.Id);

        await this.Servico.AlterarAsync(
            pontaCarteira.Id,
            Transferencia(this.banco.Id, this.carteira.Id, 60m) with { ContaPaginaId = this.carteira.Id, ConfirmarSaldo = true },
            CancellationToken.None);

        var noBanco = (await this.Servico.ObterMovimentacaoAsync(this.banco.Id, Dia, CancellationToken.None)).Lancamentos.Single();
        var naCarteira = (await this.Servico.ObterMovimentacaoAsync(this.carteira.Id, Dia, CancellationToken.None)).Lancamentos.Single();
        Assert.Equal(("T1", 60m), (noBanco.Numero, noBanco.Valor));
        Assert.Null(naCarteira.Numero);
        Assert.Equal(OperacaoLancamento.Transferencia, noBanco.Operacao);
    }

    /// <summary>Sem operação, criar e alterar recusam o lançamento, sem gravar.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task SemOperacao_CriarEAlterar_LancaRegraNegocio()
    {
        await this.CriarAsync(Gasto(this.carteira.Id, 10m));
        var gravacoes = this.unidade.Gravacoes;

        var aoCriar = await Assert.ThrowsAsync<RegraNegocioException>(
            () => this.Servico.CriarAsync(Gasto(this.carteira.Id, 10m) with { Operacao = null }, CancellationToken.None));
        var aoAlterar = await Assert.ThrowsAsync<RegraNegocioException>(
            () => this.Servico.AlterarAsync(this.lancamentos.Itens[0].Id, Gasto(this.carteira.Id, 20m) with { Operacao = null }, CancellationToken.None));

        Assert.Equal("Informe a operação do lançamento.", aoCriar.Message);
        Assert.Equal("Informe a operação do lançamento.", aoAlterar.Message);
        Assert.Equal(gravacoes, this.unidade.Gravacoes);
    }

    /// <summary>A operação não muda na alteração.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task AlterarAsync_OutraOperacao_LancaRegraNegocio()
    {
        await this.CriarAsync(Lancar(OperacaoLancamento.Cheque, this.banco.Id, 10m, "CHK01"));

        var erro = await Assert.ThrowsAsync<RegraNegocioException>(
            () => this.Servico.AlterarAsync(this.lancamentos.Itens[0].Id, Lancar(OperacaoLancamento.Retirada, this.banco.Id, 10m), CancellationToken.None));

        Assert.Equal("A operação do lançamento não muda na alteração.", erro.Message);
    }

    /// <summary>O saldo de hoje deixa de fora os lançamentos com data depois de hoje.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task ObterMovimentacaoAsync_LancamentoFuturo_SaldoHojeSemEle()
    {
        await this.CriarAsync(Lancar(OperacaoLancamento.Deposito, this.banco.Id, 1000m));
        await this.CriarAsync(Lancar(OperacaoLancamento.Cheque, this.banco.Id, 300m) with { Data = Dia.AddDays(5) });

        var movimentacao = await this.Servico.ObterMovimentacaoAsync(this.banco.Id, Dia, CancellationToken.None);

        Assert.Equal((1000m, 700m), (movimentacao.SaldoHoje, movimentacao.SaldoFinal));
    }

    // A Corrente começa zerada: as saídas já vão confirmadas para não parar no aviso de saldo negativo.
    private static SalvarLancamentoDto Lancar(OperacaoLancamento operacao, Guid contaId, decimal valor, string? numero = null) =>
        new(operacao, contaId, null, Dia, valor, "Padaria", "Alimentação", null, null, numero, contaId, true);

    private static SalvarLancamentoDto Gasto(Guid contaId, decimal valor) =>
        new(OperacaoLancamento.Gasto, contaId, null, Dia, valor, "Padaria", "Alimentação", "Pão", null, null, contaId, false);

    private static SalvarLancamentoDto Recebimento(Guid contaId, decimal valor) =>
        new(OperacaoLancamento.Recebimento, contaId, null, Dia, valor, "Salário", "Renda", null, null, null, contaId, false);

    private static SalvarLancamentoDto Transferencia(Guid de, Guid para, decimal valor) =>
        new(OperacaoLancamento.Transferencia, de, para, Dia, valor, "Transferência", null, null, null, null, de, false);

    private async Task CriarAsync(SalvarLancamentoDto dados)
    {
        var resultado = await this.Servico.CriarAsync(dados, CancellationToken.None);
        Assert.True(resultado.Gravado);
    }
}
