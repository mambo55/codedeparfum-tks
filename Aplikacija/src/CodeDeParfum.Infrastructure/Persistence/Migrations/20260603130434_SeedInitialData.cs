using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace CodeDeParfum.Infrastructure.Persistence.Migrations
{

    public partial class SeedInitialData : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Country", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[] { new Guid("d34360e2-7634-49c0-9d04-629b359f635c"), "France", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luxury fashion house", "Dior", null });

            migrationBuilder.InsertData(
                table: "Notes",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Citrusy and fresh", "Bergamot", null },
                    { new Guid("c54360e2-7634-49c0-9d04-629b359f635f"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Musky and woody", "Ambroxan", null }
                });

            migrationBuilder.InsertData(
                table: "Perfumes",
                columns: new[] { "Id", "BrandId", "CreatedAt", "Description", "ImageUrl", "Name", "UpdatedAt", "Year" },
                values: new object[] { new Guid("a54360e2-7634-49c0-9d04-629b359f635d"), new Guid("d34360e2-7634-49c0-9d04-629b359f635c"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A radically fresh composition", "https://example.com/sauvage.jpg", "Sauvage", null, 2015 });

            migrationBuilder.InsertData(
                table: "PerfumeNotes",
                columns: new[] { "NoteId", "PerfumeId" },
                values: new object[,]
                {
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("a54360e2-7634-49c0-9d04-629b359f635d") },
                    { new Guid("c54360e2-7634-49c0-9d04-629b359f635f"), new Guid("a54360e2-7634-49c0-9d04-629b359f635d") }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("a54360e2-7634-49c0-9d04-629b359f635d") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("c54360e2-7634-49c0-9d04-629b359f635f"), new Guid("a54360e2-7634-49c0-9d04-629b359f635d") });

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("b54360e2-7634-49c0-9d04-629b359f635e"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("c54360e2-7634-49c0-9d04-629b359f635f"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("a54360e2-7634-49c0-9d04-629b359f635d"));

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("d34360e2-7634-49c0-9d04-629b359f635c"));
        }
    }
}
