using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaSalao.Migrations
{
    /// <inheritdoc />
    public partial class AjusteFinalEstrutura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Agendamentos_Horarios_HorarioId",
                table: "Agendamentos");

            migrationBuilder.DropIndex(
                name: "IX_Agendamentos_HorarioId",
                table: "Agendamentos");

            migrationBuilder.DropColumn(
                name: "Data",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "HorarioId",
                table: "Agendamentos");

            migrationBuilder.RenameColumn(
                name: "HoraInicio",
                table: "Horarios",
                newName: "Saida");

            migrationBuilder.RenameColumn(
                name: "HoraFim",
                table: "Horarios",
                newName: "Entrada");

            migrationBuilder.RenameColumn(
                name: "Disponivel",
                table: "Horarios",
                newName: "Trabalha");

            migrationBuilder.RenameColumn(
                name: "DataAgendamento",
                table: "Agendamentos",
                newName: "DataHoraInicio");

            migrationBuilder.AddColumn<int>(
                name: "DiaSemana",
                table: "Horarios",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "FimIntervalo",
                table: "Horarios",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "InicioIntervalo",
                table: "Horarios",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataHoraFim",
                table: "Agendamentos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiaSemana",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "FimIntervalo",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "InicioIntervalo",
                table: "Horarios");

            migrationBuilder.DropColumn(
                name: "DataHoraFim",
                table: "Agendamentos");

            migrationBuilder.RenameColumn(
                name: "Trabalha",
                table: "Horarios",
                newName: "Disponivel");

            migrationBuilder.RenameColumn(
                name: "Saida",
                table: "Horarios",
                newName: "HoraInicio");

            migrationBuilder.RenameColumn(
                name: "Entrada",
                table: "Horarios",
                newName: "HoraFim");

            migrationBuilder.RenameColumn(
                name: "DataHoraInicio",
                table: "Agendamentos",
                newName: "DataAgendamento");

            migrationBuilder.AddColumn<DateTime>(
                name: "Data",
                table: "Horarios",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "HorarioId",
                table: "Agendamentos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_HorarioId",
                table: "Agendamentos",
                column: "HorarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Agendamentos_Horarios_HorarioId",
                table: "Agendamentos",
                column: "HorarioId",
                principalTable: "Horarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
