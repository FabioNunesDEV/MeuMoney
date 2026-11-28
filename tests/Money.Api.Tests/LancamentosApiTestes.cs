// <copyright file="LancamentosApiTestes.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using System.Net;
using System.Net.Http.Json;
using Money.Api.Comum;
using Money.Domain.Contas;
using Money.Domain.Lancamentos;
using Money.Services.Contas;
using Money.Services.Lancamentos;

namespace Money.Api.Tests;

/// <summary>Testes da API de lançamentos de ponta a ponta: HTTP, serviços e SQLite temporário.</summary>
public sealed class LancamentosApiTestes : TesteDeApi
{
    private static readonly DateOnly Dia = new(2026, 11, 22);

    /// <summary>Gasto, recebimento e transferência aparecem na movimentação e no saldo do gerenciador.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Lancar_GastoRecebimentoETransferencia_RefleteNaMovimentacaoENoGerenciador()
    {
        var carteira = await this.CriarContaAsync("Carteira", 100m);
        var cofre = await this.CriarContaAsync("Cofre", 0m);

        await this.LancarAsync(Gasto(carteira, 30m));
        await this.LancarAsync(Gasto(carteira, 50m) with { Operacao = OperacaoLancamento.Recebimento, NomeFavorecido = "Salário", NomeCategoria = "Renda" });
        await this.LancarAsync(Transferencia(carteira, cofre, 40m));

        var movimentacao = await this.Cliente.GetFromJsonAsync<MovimentacaoDto>($"/api/contas/{carteira}/lancamentos?hoje=2026-11-22", Json);
        Assert.NotNull(movimentacao);
        Assert.Equal([70m, 120m, 80m], movimentacao.Lancamentos.Select(l => l.SaldoApos));
        Assert.Equal("Cofre", movimentacao.Lancamentos[2].NomeOutraConta);

        var gerenciador = await this.Cliente.GetFromJsonAsync<GerenciadorContasDto>("/api/contas", Json);
        Assert.NotNull(gerenciador);
        Assert.Equal(80m, gerenciador.Contas.Single(c => c.Nome == "Carteira").Saldo);
        Assert.Equal(40m, gerenciador.Contas.Single(c => c.Nome == "Cofre").Saldo);
        Assert.Equal(120m, Assert.Single(gerenciador.Totais).Total);
    }

    /// <summary>Sem confirmação, o gasto que deixa a conta negativa volta sem gravar; confirmado, grava.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Lancar_SaldoNegativo_PedeConfirmacaoAntesDeGravar()
    {
        var carteira = await this.CriarContaAsync("Carteira", 20m);

        var semConfirmar = await this.LancarAsync(Gasto(carteira, 50m));
        Assert.False(semConfirmar.Gravado);
        Assert.Equal(-30m, Assert.Single(semConfirmar.Avisos).SaldoFinal);
        Assert.Equal(20m, await this.SaldoAsync(carteira));

        var confirmado = await this.LancarAsync(Gasto(carteira, 50m) with { ConfirmarSaldo = true });
        Assert.True(confirmado.Gravado);
        Assert.Equal(-30m, await this.SaldoAsync(carteira));
    }

    /// <summary>
    /// Na Corrente com limite, o cheque que passa do mínimo volta sem gravar, com o mínimo no aviso;
    /// confirmado, grava, e a conta devolve o disponível.
    /// </summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Lancar_AlemDoLimite_AvisaComOMinimoEConfirmadoGrava()
    {
        var dados = new SalvarContaDto { Tipo = TipoConta.Corrente, Nome = "Banco", SaldoInformado = 100m, SaldoMinimo = -1000m };
        var banco = (await (await this.Cliente.PostAsJsonAsync("/api/contas", dados, Json)).Content.ReadFromJsonAsync<ContaDto>(Json))?.Id
            ?? throw new InvalidOperationException("Conta sem Id.");
        var cheque = Gasto(banco, 1300m) with { Operacao = OperacaoLancamento.Cheque };

        var semConfirmar = await this.LancarAsync(cheque);
        Assert.False(semConfirmar.Gravado);
        var aviso = Assert.Single(semConfirmar.Avisos);
        Assert.Equal((-1200m, -1000m), (aviso.SaldoFinal, aviso.SaldoMinimo));

        Assert.True((await this.LancarAsync(cheque with { ConfirmarSaldo = true })).Gravado);
        Assert.Contains("\"disponivel\":-200", await this.Cliente.GetStringAsync($"/api/contas/{banco}"));
    }

    /// <summary>Montante negativo volta como 400 com a mensagem para exibir.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Lancar_MontanteNegativo_Devolve400ComMensagem()
    {
        var carteira = await this.CriarContaAsync("Carteira", 20m);

        var resposta = await this.Cliente.PostAsJsonAsync("/api/lancamentos", Gasto(carteira, -10m), Json);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var erro = await resposta.Content.ReadFromJsonAsync<ErroDto>(Json);
        Assert.Equal("O montante deve ser maior que zero.", erro?.Mensagem);
    }

    /// <summary>Excluir uma ponta da transferência a tira das duas contas.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Excluir_Transferencia_SaiDasDuasContas()
    {
        var carteira = await this.CriarContaAsync("Carteira", 100m);
        var cofre = await this.CriarContaAsync("Cofre", 0m);
        await this.LancarAsync(Transferencia(carteira, cofre, 40m));
        var noCofre = await this.Cliente.GetFromJsonAsync<MovimentacaoDto>($"/api/contas/{cofre}/lancamentos?hoje=2026-11-22", Json);

        (await this.Cliente.DeleteAsync($"/api/lancamentos/{noCofre?.Lancamentos.Single().Id}")).EnsureSuccessStatusCode();

        Assert.Equal(100m, await this.SaldoAsync(carteira));
        Assert.Equal(0m, await this.SaldoAsync(cofre));
        var naCarteira = await this.Cliente.GetFromJsonAsync<MovimentacaoDto>($"/api/contas/{carteira}/lancamentos?hoje=2026-11-22", Json);
        Assert.NotNull(naCarteira);
        Assert.Empty(naCarteira.Lancamentos);
    }

    /// <summary>O histórico devolve os pontos do degrau e o resumo do período.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Historico_GastoERecebimento_DevolvePontosEResumo()
    {
        var carteira = await this.CriarContaAsync("Carteira", 100m);
        await this.LancarAsync(Gasto(carteira, 30m) with { Data = new DateOnly(2026, 11, 10) });
        await this.LancarAsync(Gasto(carteira, 50m) with { Operacao = OperacaoLancamento.Recebimento, Data = new DateOnly(2026, 11, 15) });

        var historico = await this.Cliente.GetFromJsonAsync<HistoricoSaldoDto>(
            $"/api/contas/{carteira}/historico?de=2026-11-01&ate=2026-11-20", Json);

        Assert.NotNull(historico);
        Assert.Equal([100m, 70m, 120m, 120m], historico.Pontos.Select(p => p.Saldo));
        Assert.Equal((70m, 120m), (historico.Menor, historico.Final));
    }

    /// <summary>
    /// Na Corrente, o cheque grava com número e o próximo é sugerido; um cheque futuro fica fora do saldo
    /// de hoje. As opções trazem as quatro operações e os rótulos da Corrente.
    /// </summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Corrente_ChequeNumeradoEFuturo_OpcoesESaldoDeHoje()
    {
        var banco = await this.CriarContaAsync("Banco", 1000m, TipoConta.Corrente);

        await this.LancarAsync(Gasto(banco, 84m) with { Operacao = OperacaoLancamento.Cheque, Numero = "CHK01" });
        await this.LancarAsync(Gasto(banco, 300m) with { Operacao = OperacaoLancamento.Cheque, Numero = "CHK02", Data = Dia.AddDays(5) });

        var movimentacao = await this.Cliente.GetFromJsonAsync<MovimentacaoDto>($"/api/contas/{banco}/lancamentos?hoje=2026-11-22", Json);
        Assert.NotNull(movimentacao);
        Assert.Equal(["CHK01", "CHK02"], movimentacao.Lancamentos.Select(l => l.Numero));
        Assert.Equal((916m, 616m), (movimentacao.SaldoHoje, movimentacao.SaldoFinal));

        var opcoes = await this.Cliente.GetFromJsonAsync<OpcoesLancamentoDto>($"/api/lancamentos/opcoes?contaId={banco}", Json);
        Assert.NotNull(opcoes);
        Assert.Equal(
            [OperacaoLancamento.Cheque, OperacaoLancamento.Deposito, OperacaoLancamento.Transferencia, OperacaoLancamento.Retirada],
            opcoes.Operacoes.Select(o => o.Operacao));
        Assert.Equal("CHK03", opcoes.Operacoes[0].ProximoNumero);
        Assert.Equal(("Pagamento", "Depósito"), (opcoes.RotuloSaida, opcoes.RotuloEntrada));
    }

    /// <summary>Lançamento sem operação volta como 400 com a mensagem, em vez de virar gasto.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Lancar_SemOperacao_Devolve400ComMensagem()
    {
        var carteira = await this.CriarContaAsync("Carteira", 100m);
        var semOperacao = new { contaId = carteira, contaPaginaId = carteira, data = "2026-11-22", valor = 10m, nomeFavorecido = "Padaria", nomeCategoria = "Alimentação" };

        var resposta = await this.Cliente.PostAsJsonAsync("/api/lancamentos", semOperacao, Json);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("Informe a operação do lançamento.", (await resposta.Content.ReadFromJsonAsync<ErroDto>(Json))?.Mensagem);
        Assert.Equal(100m, await this.SaldoAsync(carteira));
    }

    /// <summary>Cheque numa conta Dinheiro volta como 400 com a mensagem.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Lancar_ChequeNaDinheiro_Devolve400ComMensagem()
    {
        var carteira = await this.CriarContaAsync("Carteira", 100m);

        var resposta = await this.Cliente.PostAsJsonAsync("/api/lancamentos", Gasto(carteira, 10m) with { Operacao = OperacaoLancamento.Cheque }, Json);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("Esta operação não existe neste tipo de conta.", (await resposta.Content.ReadFromJsonAsync<ErroDto>(Json))?.Mensagem);
    }

    private static SalvarLancamentoDto Gasto(Guid conta, decimal valor) =>
        new(OperacaoLancamento.Gasto, conta, null, Dia, valor, "Padaria", "Alimentação", null, null, null, conta, false);

    private static SalvarLancamentoDto Transferencia(Guid de, Guid para, decimal valor) =>
        new(OperacaoLancamento.Transferencia, de, para, Dia, valor, "Transferência", null, null, null, null, de, false);

    private async Task<Guid> CriarContaAsync(string nome, decimal saldo, TipoConta tipo = TipoConta.Dinheiro)
    {
        var dados = new SalvarContaDto { Tipo = tipo, Nome = nome, SaldoInformado = saldo };
        var resposta = await this.Cliente.PostAsJsonAsync("/api/contas", dados, Json);
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<ContaDto>(Json))?.Id ?? throw new InvalidOperationException("Conta sem Id.");
    }

    private async Task<ResultadoLancamentoDto> LancarAsync(SalvarLancamentoDto dados)
    {
        var resposta = await this.Cliente.PostAsJsonAsync("/api/lancamentos", dados, Json);
        resposta.EnsureSuccessStatusCode();
        return await resposta.Content.ReadFromJsonAsync<ResultadoLancamentoDto>(Json)
            ?? throw new InvalidOperationException("Resposta vazia.");
    }

    private async Task<decimal> SaldoAsync(Guid conta)
    {
        return (await this.Cliente.GetFromJsonAsync<ContaDto>($"/api/contas/{conta}", Json))?.Saldo
            ?? throw new InvalidOperationException("Conta não encontrada.");
    }
}
