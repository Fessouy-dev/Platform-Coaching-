using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Plateform_Coaching.Migrations
{
    /// <inheritdoc />
    public partial class SecondMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PackAchats");

            migrationBuilder.RenameColumn(
                name: "Methode_Paiment",
                table: "Paiements",
                newName: "MethodePaiement");

            migrationBuilder.AddColumn<int>(
                name: "PackId",
                table: "Paiements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_PackId",
                table: "Paiements",
                column: "PackId");

            migrationBuilder.AddForeignKey(
                name: "FK_Paiements_Packs_PackId",
                table: "Paiements",
                column: "PackId",
                principalTable: "Packs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Paiements_Packs_PackId",
                table: "Paiements");

            migrationBuilder.DropIndex(
                name: "IX_Paiements_PackId",
                table: "Paiements");

            migrationBuilder.DropColumn(
                name: "PackId",
                table: "Paiements");

            migrationBuilder.RenameColumn(
                name: "MethodePaiement",
                table: "Paiements",
                newName: "Methode_Paiment");

            migrationBuilder.CreateTable(
                name: "PackAchats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    PackId = table.Column<int>(type: "int", nullable: false),
                    DateAchat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackAchats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackAchats_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PackAchats_Packs_PackId",
                        column: x => x.PackId,
                        principalTable: "Packs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PackAchats_ClientId",
                table: "PackAchats",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PackAchats_PackId",
                table: "PackAchats",
                column: "PackId");
        }
    }
}
