// <copyright file="ResultadoLancamentoDto.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

namespace Money.Services.Lancamentos;

/// <summary>
/// Resultado de incluir ou alterar: gravado, ou à espera de confirmação porque alguma conta ficaria
/// abaixo da referência (o saldo mínimo, ou zero).
/// </summary>
/// <param name="Gravado">Indica se o lançamento foi gravado.</param>
/// <param name="Avisos">Contas que ficariam abaixo da referência; vazia quando gravado.</param>
public sealed record ResultadoLancamentoDto(bool Gravado, IReadOnlyList<AvisoSaldoDto> Avisos);
