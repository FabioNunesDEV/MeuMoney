// <copyright file="OpcoesLancamentoDto.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

namespace Money.Services.Lancamentos;

/// <summary>Listas e textos que o formulário e a grade da Movimentação usam.</summary>
/// <param name="Favorecidos">Favorecidos já usados, com a sugestão do último uso.</param>
/// <param name="Categorias">Categorias com as subcategorias.</param>
/// <param name="Contas">Contas compatíveis com a conta: com movimentação, abertas e da mesma moeda (ela inclusive).</param>
/// <param name="Operacoes">Operações do tipo da conta, na ordem das abas.</param>
/// <param name="RotuloSaida">Nome da coluna de saída da grade.</param>
/// <param name="RotuloEntrada">Nome da coluna de entrada da grade.</param>
public sealed record OpcoesLancamentoDto(
    IReadOnlyList<FavorecidoOpcaoDto> Favorecidos,
    IReadOnlyList<CategoriaOpcaoDto> Categorias,
    IReadOnlyList<ContaOpcaoDto> Contas,
    IReadOnlyList<OperacaoDto> Operacoes,
    string RotuloSaida,
    string RotuloEntrada);
