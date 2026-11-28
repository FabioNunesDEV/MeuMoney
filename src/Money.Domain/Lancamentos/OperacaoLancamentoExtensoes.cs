// <copyright file="OperacaoLancamentoExtensoes.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

namespace Money.Domain.Lancamentos;

/// <summary>Comportamentos que dependem da operação do lançamento.</summary>
public static class OperacaoLancamentoExtensoes
{
    /// <summary>Indica o sentido da operação.</summary>
    /// <param name="operacao">Operação do lançamento.</param>
    /// <returns>Saída, entrada ou transferência.</returns>
    public static SentidoLancamento Sentido(this OperacaoLancamento operacao)
    {
        return operacao switch
        {
            OperacaoLancamento.Gasto or OperacaoLancamento.Cheque or OperacaoLancamento.Retirada => SentidoLancamento.Saida,
            OperacaoLancamento.Recebimento or OperacaoLancamento.Deposito => SentidoLancamento.Entrada,
            _ => SentidoLancamento.Transferencia,
        };
    }
}
