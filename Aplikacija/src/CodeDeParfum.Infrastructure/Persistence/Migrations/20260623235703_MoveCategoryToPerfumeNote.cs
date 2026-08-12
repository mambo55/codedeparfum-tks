using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeDeParfum.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoveCategoryToPerfumeNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Notes");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "PerfumeNotes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000001"), new Guid("11000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000002"), new Guid("11000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("11000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("11000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000005"), new Guid("11000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("11000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("11000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("11000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("11000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("11000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("11000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("11000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("11000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("22000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("22000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("22000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("22000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("22000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("22000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("22000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("22000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("22000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000014"), new Guid("22000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("22000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("22000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("33000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("33000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000014"), new Guid("33000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("33000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("33000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("33000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("33000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("33000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("33000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000002"), new Guid("44000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("44000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000013"), new Guid("44000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("44000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("44000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("44000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("44000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000013"), new Guid("44000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("44000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("44000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("44000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("44000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("44000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("55000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("55000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("55000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("55000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("55000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("55000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000015"), new Guid("55000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("55000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000005"), new Guid("55000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000016"), new Guid("55000000-0000-0000-0000-000000000003") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("a54360e2-7634-49c0-9d04-629b359f635d") },
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("c54360e2-7634-49c0-9d04-629b359f635f"), new Guid("a54360e2-7634-49c0-9d04-629b359f635d") },
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("d1000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("d1000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000019"), new Guid("d1000000-0000-0000-0000-000000000001") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("d1000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("d1000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("d1000000-0000-0000-0000-000000000002") },
                column: "Category",
                value: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "PerfumeNotes");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "Notes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000001"),
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000002"),
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000003"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000004"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000005"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000006"),
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000007"),
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000008"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000009"),
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000010"),
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000011"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000012"),
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000013"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000014"),
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000015"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000016"),
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000017"),
                column: "Category",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000018"),
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000019"),
                column: "Category",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("b54360e2-7634-49c0-9d04-629b359f635e"),
                column: "Category",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("c54360e2-7634-49c0-9d04-629b359f635f"),
                column: "Category",
                value: 3);
        }
    }
}
