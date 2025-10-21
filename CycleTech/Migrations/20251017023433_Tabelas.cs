using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CycleTechAPI.Migrations
{
    /// <inheritdoc />
    public partial class Tabelas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Coletas_Operadores_OperadorId",
                table: "Coletas");

            migrationBuilder.DropForeignKey(
                name: "FK_Coletas_PontosColeta_PontoColetaId",
                table: "Coletas");

            migrationBuilder.DropForeignKey(
                name: "FK_Coletas_Relatorios_RelatorioId",
                table: "Coletas");

            migrationBuilder.DropForeignKey(
                name: "FK_Materiais_Coletas_ColetaId",
                table: "Materiais");

            migrationBuilder.DropForeignKey(
                name: "FK_Operadores_Usuarios_UsuarioId",
                table: "Operadores");

            migrationBuilder.DropForeignKey(
                name: "FK_PontosColeta_Administradores_AdministradorId",
                table: "PontosColeta");

            migrationBuilder.DropForeignKey(
                name: "FK_Relatorios_Comunidades_ComunidadeId",
                table: "Relatorios");

            migrationBuilder.DropForeignKey(
                name: "FK_Relatorios_Materiais_MaterialId",
                table: "Relatorios");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Comunidades_ComunidadeId",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Materiais_ColetaId",
                table: "Materiais");

            migrationBuilder.DropColumn(
                name: "ColetaId",
                table: "Materiais");

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "Relatorios",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Status",
                table: "PontosColeta",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "PontosColeta",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Endereco",
                table: "PontosColeta",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Equipe",
                table: "Operadores",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Empresa",
                table: "Operadores",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UnidadeMedida",
                table: "Materiais",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Materiais",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Materiais",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Comunidades",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Localizacao",
                table: "Comunidades",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ColetaMateriais",
                columns: table => new
                {
                    ColetaId = table.Column<int>(type: "int", nullable: false),
                    ListaMaterialId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColetaMateriais", x => new { x.ColetaId, x.ListaMaterialId });
                    table.ForeignKey(
                        name: "FK_ColetaMateriais_Coletas_ColetaId",
                        column: x => x.ColetaId,
                        principalTable: "Coletas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ColetaMateriais_Materiais_ListaMaterialId",
                        column: x => x.ListaMaterialId,
                        principalTable: "Materiais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Relatorios_DataGeracao",
                table: "Relatorios",
                column: "DataGeracao");

            migrationBuilder.CreateIndex(
                name: "IX_PontosColeta_Nome",
                table: "PontosColeta",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_PontosColeta_Status",
                table: "PontosColeta",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Operadores_Empresa",
                table: "Operadores",
                column: "Empresa");

            migrationBuilder.CreateIndex(
                name: "IX_Materiais_Nome",
                table: "Materiais",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Coletas_DataColeta",
                table: "Coletas",
                column: "DataColeta");

            migrationBuilder.CreateIndex(
                name: "IX_ColetaMateriais_ListaMaterialId",
                table: "ColetaMateriais",
                column: "ListaMaterialId");

            migrationBuilder.AddForeignKey(
                name: "FK_Coletas_Operadores_OperadorId",
                table: "Coletas",
                column: "OperadorId",
                principalTable: "Operadores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Coletas_PontosColeta_PontoColetaId",
                table: "Coletas",
                column: "PontoColetaId",
                principalTable: "PontosColeta",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Coletas_Relatorios_RelatorioId",
                table: "Coletas",
                column: "RelatorioId",
                principalTable: "Relatorios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Operadores_Usuarios_UsuarioId",
                table: "Operadores",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PontosColeta_Administradores_AdministradorId",
                table: "PontosColeta",
                column: "AdministradorId",
                principalTable: "Administradores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Relatorios_Comunidades_ComunidadeId",
                table: "Relatorios",
                column: "ComunidadeId",
                principalTable: "Comunidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Relatorios_Materiais_MaterialId",
                table: "Relatorios",
                column: "MaterialId",
                principalTable: "Materiais",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Comunidades_ComunidadeId",
                table: "Usuarios",
                column: "ComunidadeId",
                principalTable: "Comunidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Coletas_Operadores_OperadorId",
                table: "Coletas");

            migrationBuilder.DropForeignKey(
                name: "FK_Coletas_PontosColeta_PontoColetaId",
                table: "Coletas");

            migrationBuilder.DropForeignKey(
                name: "FK_Coletas_Relatorios_RelatorioId",
                table: "Coletas");

            migrationBuilder.DropForeignKey(
                name: "FK_Operadores_Usuarios_UsuarioId",
                table: "Operadores");

            migrationBuilder.DropForeignKey(
                name: "FK_PontosColeta_Administradores_AdministradorId",
                table: "PontosColeta");

            migrationBuilder.DropForeignKey(
                name: "FK_Relatorios_Comunidades_ComunidadeId",
                table: "Relatorios");

            migrationBuilder.DropForeignKey(
                name: "FK_Relatorios_Materiais_MaterialId",
                table: "Relatorios");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Comunidades_ComunidadeId",
                table: "Usuarios");

            migrationBuilder.DropTable(
                name: "ColetaMateriais");

            migrationBuilder.DropIndex(
                name: "IX_Relatorios_DataGeracao",
                table: "Relatorios");

            migrationBuilder.DropIndex(
                name: "IX_PontosColeta_Nome",
                table: "PontosColeta");

            migrationBuilder.DropIndex(
                name: "IX_PontosColeta_Status",
                table: "PontosColeta");

            migrationBuilder.DropIndex(
                name: "IX_Operadores_Empresa",
                table: "Operadores");

            migrationBuilder.DropIndex(
                name: "IX_Materiais_Nome",
                table: "Materiais");

            migrationBuilder.DropIndex(
                name: "IX_Coletas_DataColeta",
                table: "Coletas");

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                table: "Relatorios",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Status",
                table: "PontosColeta",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "PontosColeta",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Endereco",
                table: "PontosColeta",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Equipe",
                table: "Operadores",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Empresa",
                table: "Operadores",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UnidadeMedida",
                table: "Materiais",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Materiais",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Materiais",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ColetaId",
                table: "Materiais",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Comunidades",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Localizacao",
                table: "Comunidades",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Materiais_ColetaId",
                table: "Materiais",
                column: "ColetaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Coletas_Operadores_OperadorId",
                table: "Coletas",
                column: "OperadorId",
                principalTable: "Operadores",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Coletas_PontosColeta_PontoColetaId",
                table: "Coletas",
                column: "PontoColetaId",
                principalTable: "PontosColeta",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Coletas_Relatorios_RelatorioId",
                table: "Coletas",
                column: "RelatorioId",
                principalTable: "Relatorios",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Materiais_Coletas_ColetaId",
                table: "Materiais",
                column: "ColetaId",
                principalTable: "Coletas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Operadores_Usuarios_UsuarioId",
                table: "Operadores",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PontosColeta_Administradores_AdministradorId",
                table: "PontosColeta",
                column: "AdministradorId",
                principalTable: "Administradores",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Relatorios_Comunidades_ComunidadeId",
                table: "Relatorios",
                column: "ComunidadeId",
                principalTable: "Comunidades",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Relatorios_Materiais_MaterialId",
                table: "Relatorios",
                column: "MaterialId",
                principalTable: "Materiais",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Comunidades_ComunidadeId",
                table: "Usuarios",
                column: "ComunidadeId",
                principalTable: "Comunidades",
                principalColumn: "Id");
        }
    }
}
