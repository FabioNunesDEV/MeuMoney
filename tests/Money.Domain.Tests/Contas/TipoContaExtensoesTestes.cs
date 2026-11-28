// <copyright file="TipoContaExtensoesTestes.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Money.Domain.Contas;
using Money.Domain.Lancamentos;

namespace Money.Domain.Tests.Contas;

/// <summary>Testes dos comportamentos por tipo de conta.</summary>
public class TipoContaExtensoesTestes
{
    /// <summary>Só cartão de crédito e passivo representam dívida.</summary>
    /// <param name="tipo">Tipo testado.</param>
    /// <param name="esperado">Resultado esperado.</param>
    [Theory]
    [InlineData(TipoConta.Corrente, false)]
    [InlineData(TipoConta.Poupanca, false)]
    [InlineData(TipoConta.Dinheiro, false)]
    [InlineData(TipoConta.CartaoCredito, true)]
    [InlineData(TipoConta.Investimento, false)]
    [InlineData(TipoConta.Ativo, false)]
    [InlineData(TipoConta.Passivo, true)]
    public void RepresentaDivida_PorTipo_DevolveEsperado(TipoConta tipo, bool esperado)
    {
        Assert.Equal(esperado, tipo.RepresentaDivida());
    }

    /// <summary>Só corrente, poupança e dinheiro podem ser conta caixa.</summary>
    /// <param name="tipo">Tipo testado.</param>
    /// <param name="esperado">Resultado esperado.</param>
    [Theory]
    [InlineData(TipoConta.Corrente, true)]
    [InlineData(TipoConta.Poupanca, true)]
    [InlineData(TipoConta.Dinheiro, true)]
    [InlineData(TipoConta.CartaoCredito, false)]
    [InlineData(TipoConta.Investimento, false)]
    [InlineData(TipoConta.Ativo, false)]
    [InlineData(TipoConta.Passivo, false)]
    public void PodeSerCaixa_PorTipo_DevolveEsperado(TipoConta tipo, bool esperado)
    {
        Assert.Equal(esperado, tipo.PodeSerCaixa());
    }

    /// <summary>Só corrente e poupança têm saldo mínimo.</summary>
    /// <param name="tipo">Tipo testado.</param>
    /// <param name="esperado">Resultado esperado.</param>
    [Theory]
    [InlineData(TipoConta.Corrente, true)]
    [InlineData(TipoConta.Poupanca, true)]
    [InlineData(TipoConta.Dinheiro, false)]
    [InlineData(TipoConta.CartaoCredito, false)]
    [InlineData(TipoConta.Investimento, false)]
    [InlineData(TipoConta.Ativo, false)]
    [InlineData(TipoConta.Passivo, false)]
    public void TemSaldoMinimo_PorTipo_DevolveEsperado(TipoConta tipo, bool esperado)
    {
        Assert.Equal(esperado, tipo.TemSaldoMinimo());
    }

    /// <summary>Por ora, só a corrente pede o número da conta no assistente.</summary>
    /// <param name="tipo">Tipo testado.</param>
    /// <param name="esperado">Resultado esperado.</param>
    [Theory]
    [InlineData(TipoConta.Corrente, true)]
    [InlineData(TipoConta.Poupanca, false)]
    [InlineData(TipoConta.Dinheiro, false)]
    [InlineData(TipoConta.CartaoCredito, false)]
    [InlineData(TipoConta.Investimento, false)]
    [InlineData(TipoConta.Ativo, false)]
    [InlineData(TipoConta.Passivo, false)]
    public void PedeNumeroNaCriacao_PorTipo_DevolveEsperado(TipoConta tipo, bool esperado)
    {
        Assert.Equal(esperado, tipo.PedeNumeroNaCriacao());
    }

    /// <summary>Dinheiro e Corrente têm as suas operações, na ordem das abas; os demais tipos, nenhuma.</summary>
    [Fact]
    public void Operacoes_PorTipo_NaOrdemDasAbas()
    {
        Assert.Equal(
            [OperacaoLancamento.Gasto, OperacaoLancamento.Recebimento, OperacaoLancamento.Transferencia],
            TipoConta.Dinheiro.Operacoes());
        Assert.Equal(
            [OperacaoLancamento.Cheque, OperacaoLancamento.Deposito, OperacaoLancamento.Transferencia, OperacaoLancamento.Retirada],
            TipoConta.Corrente.Operacoes());
        Assert.Empty(TipoConta.Poupanca.Operacoes());
        Assert.True(TipoConta.Corrente.TemMovimentacao());
        Assert.False(TipoConta.CartaoCredito.TemMovimentacao());
    }

    /// <summary>A operação principal de cada sentido, usada ao mover de outro tipo.</summary>
    /// <param name="tipo">Tipo de destino.</param>
    /// <param name="sentido">Sentido do lançamento.</param>
    /// <param name="esperada">Operação esperada.</param>
    [Theory]
    [InlineData(TipoConta.Dinheiro, SentidoLancamento.Saida, OperacaoLancamento.Gasto)]
    [InlineData(TipoConta.Dinheiro, SentidoLancamento.Entrada, OperacaoLancamento.Recebimento)]
    [InlineData(TipoConta.Corrente, SentidoLancamento.Saida, OperacaoLancamento.Retirada)]
    [InlineData(TipoConta.Corrente, SentidoLancamento.Entrada, OperacaoLancamento.Deposito)]
    [InlineData(TipoConta.Corrente, SentidoLancamento.Transferencia, OperacaoLancamento.Transferencia)]
    public void OperacaoPrincipal_PorTipoESentido_DevolveEsperada(TipoConta tipo, SentidoLancamento sentido, OperacaoLancamento esperada)
    {
        Assert.Equal(esperada, tipo.OperacaoPrincipal(sentido));
    }
}
