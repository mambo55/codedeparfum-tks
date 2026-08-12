using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDeParfum.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDescriptionFromBrandAndNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Brands");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Notes",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Brands",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "Description",
                value: "Bold Italian fashion house known for opulent and daring designs.");

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "Description",
                value: "Epitome of French luxury and elegance, founded by Coco Chanel.");

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "Description",
                value: "Italian fashion powerhouse renowned for clean, sophisticated lines.");

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                column: "Description",
                value: "Prestigious niche perfume house with over 250 years of history.");

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                column: "Description",
                value: "Provocative and luxurious American fashion brand known for bold scents.");

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("d34360e2-7634-49c0-9d04-629b359f635c"),
                column: "Description",
                value: "Iconic French luxury fashion house known for timeless elegance.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000001"),
                column: "Description",
                value: "Cool, crisp and invigorating herbal freshness.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000002"),
                column: "Description",
                value: "Fresh, fruity sweetness with a crisp edge.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000003"),
                column: "Description",
                value: "Sweet, warm and slightly almond-like.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000004"),
                column: "Description",
                value: "Rich, sweet and comforting warmth.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000005"),
                column: "Description",
                value: "Earthy, smoky and dry woody character.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000006"),
                column: "Description",
                value: "Bright, zesty citrus burst.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000007"),
                column: "Description",
                value: "Dry, crisp and elegant woody note.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000008"),
                column: "Description",
                value: "Dark, earthy and slightly sweet with depth.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000009"),
                column: "Description",
                value: "Classic floral, romantic and timeless.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000010"),
                column: "Description",
                value: "Rich white floral, sensual and intoxicating.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000011"),
                column: "Description",
                value: "Creamy, smooth and warm wood.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000012"),
                column: "Description",
                value: "Spicy, sharp and invigorating.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000013"),
                column: "Description",
                value: "Deep, green and forest-like.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000014"),
                column: "Description",
                value: "Delicate orange blossom, fresh and slightly sweet.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000015"),
                column: "Description",
                value: "Rare and precious resinous wood, deeply complex.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000016"),
                column: "Description",
                value: "Warm, slightly sweet and smoky.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000017"),
                column: "Description",
                value: "Clean, soft and skin-like sensuality.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000018"),
                column: "Description",
                value: "Powdery, floral and slightly earthy.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000019"),
                column: "Description",
                value: "Powdery, soft and elegant floral.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("b54360e2-7634-49c0-9d04-629b359f635e"),
                column: "Description",
                value: "Citrusy and fresh, a staple of classic perfumery.");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("c54360e2-7634-49c0-9d04-629b359f635f"),
                column: "Description",
                value: "Warm, musky and woody with an animalic edge.");
        }
    }
}
