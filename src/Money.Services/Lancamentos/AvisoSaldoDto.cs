// <copyright file="AvisoSaldoDto.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Money.Services.Contas;

namespace Money.Services.Lancamentos;

/// <summary>Conta que ficaria abaixo da referência (o saldo mínimo, ou zero) se o lançamento fosse gravado.</summary>
/// <param name="ContaId">Id da conta.</param>
/// <param name="NomeConta">Nome da conta.</param>
/// <param name="SaldoFinal">Saldo em que a conta ficaria.</param>
/// <param name="SaldoMinimo">Saldo mínimo da conta, quando é ele a referência; vazio quando a referência é zero.</param>
/// <param name="Moeda">Moeda da conta.</param>
public sealed record AvisoSaldoDto(Guid ContaId, string NomeConta, decimal SaldoFinal, decimal? SaldoMinimo, MoedaDto Moeda);
