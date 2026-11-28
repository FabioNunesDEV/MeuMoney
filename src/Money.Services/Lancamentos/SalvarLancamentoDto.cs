// <copyright file="SalvarLancamentoDto.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Money.Domain.Lancamentos;

namespace Money.Services.Lancamentos;

/// <summary>Dados do formulário de lançamento, para incluir ou alterar.</summary>
/// <param name="Operacao">Operação (a aba); não muda na alteração.</param>
/// <param name="ContaId">Conta do lançamento; na transferência, a conta De.</param>
/// <param name="ContaDestinoId">Na transferência, a conta Para; vazio nos demais.</param>
/// <param name="Data">Data do lançamento.</param>
/// <param name="Valor">Montante, sempre positivo.</param>
/// <param name="NomeFavorecido">"Pagar a" ou "De": nome existente ou novo.</param>
/// <param name="NomeCategoria">Categoria: nome existente ou novo; ignorada na transferência.</param>
/// <param name="NomeSubcategoria">Subcategoria opcional da categoria.</param>
/// <param name="Memo">Observação opcional.</param>
/// <param name="Numero">Número opcional; na transferência, fica só na ponta da conta da página.</param>
/// <param name="ContaPaginaId">Conta da página em que o lançamento foi digitado.</param>
/// <param name="ConfirmarSaldoNegativo">Grava mesmo que uma conta fique abaixo do saldo mínimo (ou de zero).</param>
public sealed record SalvarLancamentoDto(
    OperacaoLancamento Operacao,
    Guid ContaId,
    Guid? ContaDestinoId,
    DateOnly Data,
    decimal Valor,
    string? NomeFavorecido,
    string? NomeCategoria,
    string? NomeSubcategoria,
    string? Memo,
    string? Numero,
    Guid ContaPaginaId,
    bool ConfirmarSaldoNegativo);
