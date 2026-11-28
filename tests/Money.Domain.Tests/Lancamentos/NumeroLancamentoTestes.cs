// <copyright file="NumeroLancamentoTestes.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Money.Domain.Lancamentos;

namespace Money.Domain.Tests.Lancamentos;

/// <summary>Testes da sugestão do próximo número.</summary>
public class NumeroLancamentoTestes
{
    /// <summary>Os algarismos do fim são somados de 1, com os zeros à esquerda mantidos.</summary>
    /// <param name="ultimo">Último número usado.</param>
    /// <param name="esperado">Número sugerido.</param>
    [Theory]
    [InlineData("CHK01", "CHK02")]
    [InlineData("chk1", "chk2")]
    [InlineData("CHK09", "CHK10")]
    [InlineData("CHK99", "CHK100")]
    [InlineData("007", "008")]
    [InlineData("9", "10")]
    [InlineData("A1-05", "A1-06")]
    public void Proximo_TerminaEmAlgarismo_SomaUm(string ultimo, string esperado)
    {
        Assert.Equal(esperado, NumeroLancamento.Proximo(ultimo));
    }

    /// <summary>Sem algarismo no fim, ou sem número anterior, não há sugestão.</summary>
    /// <param name="ultimo">Último número usado.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("12A")]
    public void Proximo_SemAlgarismoNoFim_DevolveNulo(string? ultimo)
    {
        Assert.Null(NumeroLancamento.Proximo(ultimo));
    }
}
