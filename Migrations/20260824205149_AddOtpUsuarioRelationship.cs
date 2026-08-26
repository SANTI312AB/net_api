using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace net_api.Migrations
{
    /// <inheritdoc />
    public partial class AddOtpUsuarioRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "id_usuario",
                table: "Otps",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Otps_id_usuario",
                table: "Otps",
                column: "id_usuario");

            migrationBuilder.AddForeignKey(
                name: "FK_Otps_Usuarios_id_usuario",
                table: "Otps",
                column: "id_usuario",
                principalTable: "Usuarios",
                principalColumn: "id_usuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Otps_Usuarios_id_usuario",
                table: "Otps");

            migrationBuilder.DropIndex(
                name: "IX_Otps_id_usuario",
                table: "Otps");

            migrationBuilder.DropColumn(
                name: "id_usuario",
                table: "Otps");
        }
    }
}
