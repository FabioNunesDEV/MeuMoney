// <copyright file="AdicionarOperacaoENumeroTestes.cs" company="Fábio Nunes">
// Copyright (c) 2026 Fábio Nunes. Licenciado sob a licença MIT.
// </copyright>

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Money.Data.Sqlite;
using Money.Domain.Lancamentos;
using Money.Services.Abstracoes;
using Money.Services.Lancamentos;

namespace Money.Data.Tests.Lancamentos;

/// <summary>Testes da migration que dá operação aos lançamentos já gravados.</summary>
public sealed class AdicionarOperacaoENumeroTestes : IDisposable
{
    private const string MigrationAnterior = "20261128202353_LimparSaldoMinimoDinheiro";

    private readonly string pasta = Path.Combine(Path.GetTempPath(), "MeuMoneyTests", Guid.NewGuid().ToString("N"));

    /// <summary>Gasto, recebimento e as pontas de uma transferência ganham a operação que corresponde ao tipo.</summary>
    /// <returns>Tarefa do teste.</returns>
    [Fact]
    public async Task Migrar_LancamentosAntigos_PreencheOperacao()
    {
        await using var provider = new ServiceCollection()
            .AddMoneySqlite($"Data Source={Path.Combine(this.pasta, "teste.db")}")
            .BuildServiceProvider();
        var ids = new Dictionary<string, Guid>
        {
            ["Gasto"] = Guid.CreateVersion7(),
            ["Recebimento"] = Guid.CreateVersion7(),
            ["TransferenciaSaida"] = Guid.CreateVersion7(),
            ["TransferenciaEntrada"] = Guid.CreateVersion7(),
        };

        // Banco como estava antes da migration, com um lançamento de cada tipo.
        await using (var escopo = provider.CreateAsyncScope())
        {
            var banco = escopo.ServiceProvider.GetRequiredService<MoneyDbContext>().Database;
            await banco.GetService<IMigrator>().MigrateAsync(MigrationAnterior);
            var contaId = Texto(Guid.CreateVersion7());
            var favorecidoId = Texto(Guid.CreateVersion7());
            await banco.ExecuteSqlAsync(
                $"INSERT INTO Contas (Id, Nome, Tipo, CodigoMoeda, SaldoInicial, Favorita, Encerrada) VALUES ({contaId}, 'Carteira', 'Dinheiro', 'BRL', '0.0', 0, 0)");
            await banco.ExecuteSqlAsync($"INSERT INTO Favorecidos (Id, Nome) VALUES ({favorecidoId}, 'Padaria')");
            foreach (var (tipo, id) in ids)
            {
                var textoId = Texto(id);
                await banco.ExecuteSqlAsync(
                    $"INSERT INTO Lancamentos (Id, ContaId, Tipo, Data, Valor, FavorecidoId, Situacao) VALUES ({textoId}, {contaId}, {tipo}, '2026-11-01', '10.0', {favorecidoId}, 'NaoReconciliado')");
            }
        }

        await using (var escopo = provider.CreateAsyncScope())
        {
            await escopo.ServiceProvider.GetRequiredService<IInicializadorBanco>().InicializarAsync();
        }

        await using (var escopo = provider.CreateAsyncScope())
        {
            var lancamentos = escopo.ServiceProvider.GetRequiredService<ILancamentoRepositorio>();
            async Task<OperacaoLancamento?> OperacaoDe(string tipo) =>
                (await lancamentos.ObterPorIdAsync(ids[tipo], CancellationToken.None))?.Operacao;

            Assert.Equal(OperacaoLancamento.Gasto, await OperacaoDe("Gasto"));
            Assert.Equal(OperacaoLancamento.Recebimento, await OperacaoDe("Recebimento"));
            Assert.Equal(OperacaoLancamento.Transferencia, await OperacaoDe("TransferenciaSaida"));
            Assert.Equal(OperacaoLancamento.Transferencia, await OperacaoDe("TransferenciaEntrada"));
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try
        {
            Directory.Delete(this.pasta, recursive: true);
        }
        catch (IOException)
        {
            // Limpeza best-effort de arquivo temporário.
        }
    }

    // Guid em maiúsculas, como o provedor do SQLite grava.
    private static string Texto(Guid id) => id.ToString().ToUpperInvariant();
}
