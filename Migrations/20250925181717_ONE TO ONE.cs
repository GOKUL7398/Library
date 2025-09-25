using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Migrations
{
    /// <inheritdoc />
    public partial class ONETOONE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "serialNumberId",
                table: "items",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable( 
                name: "serialNumbers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_serialNumbers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_serialNumbers_items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "items",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "items",
                columns: new[] { "Id", "Name", "Price", "serialNumberId" },
                values: new object[] { 4, "SoloLevelling", 500.0, 10 });

            migrationBuilder.InsertData(
                table: "serialNumbers",
                columns: new[] { "Id", "ItemId", "Name" },
                values: new object[] { 10, 4, "SOL04" });

            migrationBuilder.CreateIndex(
                name: "IX_serialNumbers_ItemId",
                table: "serialNumbers",
                column: "ItemId",
                unique: true,
                filter: "[ItemId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "serialNumbers");

            migrationBuilder.DeleteData(
                table: "items",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "serialNumberId",
                table: "items");
        }
    }
}
