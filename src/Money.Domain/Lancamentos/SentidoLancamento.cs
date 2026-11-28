// <copyright file="SentidoLancamento.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

namespace Money.Domain.Lancamentos;

/// <summary>Para onde o dinheiro vai: o que toda operação, em qualquer tipo de conta, faz no saldo.</summary>
public enum SentidoLancamento
{
    /// <summary>Sai da conta.</summary>
    Saida,

    /// <summary>Entra na conta.</summary>
    Entrada,

    /// <summary>Sai de uma conta e entra em outra.</summary>
    Transferencia,
}
