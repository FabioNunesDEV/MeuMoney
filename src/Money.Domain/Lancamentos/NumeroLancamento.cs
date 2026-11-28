// <copyright file="NumeroLancamento.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using System.Globalization;
using System.Numerics;

namespace Money.Domain.Lancamentos;

/// <summary>Regras do número do lançamento (cheque, depósito...).</summary>
public static class NumeroLancamento
{
    /// <summary>Tamanho máximo do número.</summary>
    public const int TamanhoMaximo = 20;

    /// <summary>
    /// Sugere o número seguinte: o mesmo texto com os algarismos do fim somados de 1, mantendo os zeros
    /// à esquerda ("CHK01" → "CHK02", "CHK99" → "CHK100").
    /// </summary>
    /// <param name="ultimo">Último número usado na operação, ou nulo.</param>
    /// <returns>O número seguinte, ou nulo se o último não terminar em algarismo.</returns>
    public static string? Proximo(string? ultimo)
    {
        if (string.IsNullOrEmpty(ultimo))
        {
            return null;
        }

        var inicioDigitos = ultimo.Length;
        while (inicioDigitos > 0 && char.IsAsciiDigit(ultimo[inicioDigitos - 1]))
        {
            inicioDigitos--;
        }

        if (inicioDigitos == ultimo.Length)
        {
            return null;
        }

        var digitos = ultimo[inicioDigitos..];

        // BigInteger: uma sequência longa de algarismos não estoura.
        var seguinte = (BigInteger.Parse(digitos, CultureInfo.InvariantCulture) + 1).ToString(CultureInfo.InvariantCulture);
        return ultimo[..inicioDigitos] + seguinte.PadLeft(digitos.Length, '0');
    }
}
