// <copyright file="OperacoesConta.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Money.Domain.Contas;
using Money.Domain.Lancamentos;

namespace Money.Services.Lancamentos;

/// <summary>
/// Textos da Movimentação por tipo de conta: rótulo de cada operação, do favorecido e das colunas de
/// saída e entrada, e se as operações têm número. Quais operações cada tipo tem é regra do domínio.
/// </summary>
internal static class OperacoesConta
{
    /// <summary>Obtém o rótulo da aba de cada operação.</summary>
    private static readonly Dictionary<OperacaoLancamento, string> Rotulos = new()
    {
        [OperacaoLancamento.Gasto] = "Gasto",
        [OperacaoLancamento.Recebimento] = "Recebimento",
        [OperacaoLancamento.Transferencia] = "Transferência",
        [OperacaoLancamento.Cheque] = "Cheque",
        [OperacaoLancamento.Deposito] = "Depósito",
        [OperacaoLancamento.Retirada] = "Retirada",
    };

    /// <summary>Indica se os lançamentos do tipo têm número (como o talão de cheques da Corrente).</summary>
    /// <param name="tipo">Tipo da conta.</param>
    /// <returns><see langword="true"/> na Corrente.</returns>
    public static bool Numera(TipoConta tipo) => tipo == TipoConta.Corrente;

    /// <summary>Rótulos das colunas de saída e de entrada da grade.</summary>
    /// <param name="tipo">Tipo da conta.</param>
    /// <returns>Pagamento e Depósito na Corrente; Gastar e Receber nos demais.</returns>
    public static (string Saida, string Entrada) RotulosColunas(TipoConta tipo) =>
        tipo == TipoConta.Corrente ? ("Pagamento", "Depósito") : ("Gastar", "Receber");

    /// <summary>Monta as operações do tipo para o formulário.</summary>
    /// <param name="tipo">Tipo da conta.</param>
    /// <param name="proximoNumero">Sugere o número seguinte de cada operação, nos tipos que numeram.</param>
    /// <returns>As operações na ordem das abas.</returns>
    public static IReadOnlyList<OperacaoDto> Listar(TipoConta tipo, Func<OperacaoLancamento, string?> proximoNumero)
    {
        var numera = Numera(tipo);
        return tipo.Operacoes()
            .Select(o => new OperacaoDto(
                o,
                Rotulos[o],
                o.Sentido(),
                numera,
                o.Sentido() == SentidoLancamento.Entrada ? "De" : "Pagar a",
                numera ? proximoNumero(o) : null))
            .ToList();
    }
}
