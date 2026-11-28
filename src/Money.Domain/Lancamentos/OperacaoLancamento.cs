// <copyright file="OperacaoLancamento.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

namespace Money.Domain.Lancamentos;

/// <summary>Operação do lançamento: a aba do formulário em que ele é registrado. Cada tipo de conta tem as suas.</summary>
public enum OperacaoLancamento
{
    /// <summary>Saída da conta Dinheiro.</summary>
    Gasto,

    /// <summary>Entrada na conta Dinheiro.</summary>
    Recebimento,

    /// <summary>Saída de uma conta e entrada em outra.</summary>
    Transferencia,

    /// <summary>Saída da conta Corrente por cheque.</summary>
    Cheque,

    /// <summary>Entrada na conta Corrente.</summary>
    Deposito,

    /// <summary>Saída da conta Corrente sem cheque (débito, saque, pagamento).</summary>
    Retirada,
}
