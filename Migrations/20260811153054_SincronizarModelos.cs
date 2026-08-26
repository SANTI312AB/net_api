using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace net_api.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Usuarios",
                newName: "id_usuario");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RefreshTokens",
                newName: "id_token");

            migrationBuilder.AddColumn<int>(
                name: "id_usuario",
                table: "Productos",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_id_usuario",
                table: "Productos",
                column: "id_usuario");

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Usuarios_id_usuario",
                table: "Productos",
                column: "id_usuario",
                principalTable: "Usuarios",
                principalColumn: "id_usuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Usuarios_id_usuario",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_id_usuario",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "id_usuario",
                table: "Productos");

            migrationBuilder.RenameColumn(
                name: "id_usuario",
                table: "Usuarios",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id_token",
                table: "RefreshTokens",
                newName: "Id");
        }
    }
}
