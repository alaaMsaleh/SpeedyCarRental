using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Application.Repository.Data.Migrations
{
    /// <inheritdoc />
    public partial class notknowhy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_Branchs_BranchId",
                table: "Cars");

            migrationBuilder.RenameColumn(
                name: "BranchId",
                table: "Cars",
                newName: "Branch");

            migrationBuilder.RenameIndex(
                name: "IX_Cars_BranchId",
                table: "Cars",
                newName: "IX_Cars_Branch");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_Branchs_Branch",
                table: "Cars",
                column: "Branch",
                principalTable: "Branchs",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cars_Branchs_Branch",
                table: "Cars");

            migrationBuilder.RenameColumn(
                name: "Branch",
                table: "Cars",
                newName: "BranchId");

            migrationBuilder.RenameIndex(
                name: "IX_Cars_Branch",
                table: "Cars",
                newName: "IX_Cars_BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_Branchs_BranchId",
                table: "Cars",
                column: "BranchId",
                principalTable: "Branchs",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
