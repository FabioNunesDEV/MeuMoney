// <copyright file="OperacaoDto.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Money.Domain.Lancamentos;

namespace Money.Services.Lancamentos;

/// <summary>Operação oferecida como aba do formulário de lançamento.</summary>
/// <param name="Operacao">Operação.</param>
/// <param name="Rotulo">Texto da aba.</param>
/// <param name="Sentido">Saída, entrada ou transferência.</param>
/// <param name="TemNumero">Indica se o formulário mostra o campo Número.</param>
/// <param name="RotuloFavorecido">Rótulo do favorecido: "Pagar a" ou "De".</param>
/// <param name="ProximoNumero">Número sugerido no Novo, se houver.</param>
public sealed record OperacaoDto(
    OperacaoLancamento Operacao,
    string Rotulo,
    SentidoLancamento Sentido,
    bool TemNumero,
    string RotuloFavorecido,
    string? ProximoNumero);
