using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinematickets.IdentityServer.Data.Migrations.ASPIdentity.UserDb
{
    /// <inheritdoc />
    public partial class MakeUserRoleTypeNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FullName",
                schema: "identityusersMap",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "UserRoleType",
                schema: "identityusersMap",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserRoleType",
                schema: "identityusersMap",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                schema: "identityusersMap",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
