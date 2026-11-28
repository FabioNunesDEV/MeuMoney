using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Money.Data.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarOperacaoENumero : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Numero",
                table: "Lancamentos",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Operacao",
                table: "Lancamentos",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            // Lançamentos de antes desta versão: a operação sai do tipo (as duas pontas viram Transferência).
            migrationBuilder.Sql("UPDATE Lancamentos SET Operacao = CASE WHEN Tipo IN ('TransferenciaSaida', 'TransferenciaEntrada') THEN 'Transferencia' ELSE Tipo END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Numero",
                table: "Lancamentos");

            migrationBuilder.DropColumn(
                name: "Operacao",
                table: "Lancamentos");
        }
    }
}
