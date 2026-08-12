using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeDeParfum.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedAllPerfumes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("d34360e2-7634-49c0-9d04-629b359f635c"),
                column: "Description",
                value: "Iconic French luxury fashion house known for timeless elegance.");

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Country", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Italy", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bold Italian fashion house known for opulent and daring designs.", "Versace", null },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "France", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Epitome of French luxury and elegance, founded by Coco Chanel.", "Chanel", null },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Italy", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Italian fashion powerhouse renowned for clean, sophisticated lines.", "Giorgio Armani", null },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "France", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Prestigious niche perfume house with over 250 years of history.", "Creed", null },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "USA", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Provocative and luxurious American fashion brand known for bold scents.", "Tom Ford", null }
                });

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

            migrationBuilder.InsertData(
                table: "Notes",
                columns: new[] { "Id", "Category", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("aa000000-0000-0000-0000-000000000001"), 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cool, crisp and invigorating herbal freshness.", "Mint", null },
                    { new Guid("aa000000-0000-0000-0000-000000000002"), 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fresh, fruity sweetness with a crisp edge.", "Apple", null },
                    { new Guid("aa000000-0000-0000-0000-000000000003"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sweet, warm and slightly almond-like.", "Tonka Bean", null },
                    { new Guid("aa000000-0000-0000-0000-000000000004"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rich, sweet and comforting warmth.", "Vanilla", null },
                    { new Guid("aa000000-0000-0000-0000-000000000005"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Earthy, smoky and dry woody character.", "Vetiver", null },
                    { new Guid("aa000000-0000-0000-0000-000000000006"), 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bright, zesty citrus burst.", "Lemon", null },
                    { new Guid("aa000000-0000-0000-0000-000000000007"), 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dry, crisp and elegant woody note.", "Cedar", null },
                    { new Guid("aa000000-0000-0000-0000-000000000008"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dark, earthy and slightly sweet with depth.", "Patchouli", null },
                    { new Guid("aa000000-0000-0000-0000-000000000009"), 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Classic floral, romantic and timeless.", "Rose", null },
                    { new Guid("aa000000-0000-0000-0000-000000000010"), 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rich white floral, sensual and intoxicating.", "Jasmine", null },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Creamy, smooth and warm wood.", "Sandalwood", null },
                    { new Guid("aa000000-0000-0000-0000-000000000012"), 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spicy, sharp and invigorating.", "Black Pepper", null },
                    { new Guid("aa000000-0000-0000-0000-000000000013"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deep, green and forest-like.", "Oakmoss", null },
                    { new Guid("aa000000-0000-0000-0000-000000000014"), 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Delicate orange blossom, fresh and slightly sweet.", "Neroli", null },
                    { new Guid("aa000000-0000-0000-0000-000000000015"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rare and precious resinous wood, deeply complex.", "Oud", null },
                    { new Guid("aa000000-0000-0000-0000-000000000016"), 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Warm, slightly sweet and smoky.", "Tobacco", null },
                    { new Guid("aa000000-0000-0000-0000-000000000017"), 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Clean, soft and skin-like sensuality.", "Musk", null },
                    { new Guid("aa000000-0000-0000-0000-000000000018"), 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Powdery, floral and slightly earthy.", "Violet", null },
                    { new Guid("aa000000-0000-0000-0000-000000000019"), 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Powdery, soft and elegant floral.", "Iris", null }
                });

            migrationBuilder.UpdateData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("a54360e2-7634-49c0-9d04-629b359f635d"),
                column: "Description",
                value: "A radically fresh and bold composition inspired by wide-open Southwestern spaces.");

            migrationBuilder.InsertData(
                table: "Perfumes",
                columns: new[] { "Id", "BrandId", "CreatedAt", "Description", "ImageUrl", "Name", "UpdatedAt", "Year" },
                values: new object[,]
                {
                    { new Guid("d1000000-0000-0000-0000-000000000001"), new Guid("d34360e2-7634-49c0-9d04-629b359f635c"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A powdery, iris-led masculine fragrance of exceptional elegance and refinement.", "https://example.com/dior-homme.jpg", "Dior Homme", null, 2005 },
                    { new Guid("d1000000-0000-0000-0000-000000000002"), new Guid("d34360e2-7634-49c0-9d04-629b359f635c"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A luminous floral bouquet celebrating femininity, beauty and joy.", "https://example.com/jadore.jpg", "J'adore", null, 1999 }
                });

            migrationBuilder.InsertData(
                table: "PerfumeNotes",
                columns: new[] { "NoteId", "PerfumeId" },
                values: new object[,]
                {
                    { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("d1000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("d1000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000019"), new Guid("d1000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("d1000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("d1000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("d1000000-0000-0000-0000-000000000002") }
                });

            migrationBuilder.InsertData(
                table: "Perfumes",
                columns: new[] { "Id", "BrandId", "CreatedAt", "Description", "ImageUrl", "Name", "UpdatedAt", "Year" },
                values: new object[,]
                {
                    { new Guid("11000000-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An intense, masculine fragrance of seduction and power inspired by Greek mythology.", "https://example.com/versace-eros.jpg", "Eros", null, 2012 },
                    { new Guid("11000000-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A fresh Mediterranean fragrance capturing the essence of the sea and Italian elegance.", "https://example.com/versace-pour-homme.jpg", "Pour Homme", null, 2008 },
                    { new Guid("11000000-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A bold aquatic fragrance inspired by the Versace man — strong, confident and modern.", "https://example.com/versace-dylan-blue.jpg", "Dylan Blue", null, 2016 },
                    { new Guid("22000000-0000-0000-0000-000000000001"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A woody aromatic fragrance for the man who defies convention and forges his own path.", "https://example.com/bleu-de-chanel.jpg", "Bleu de Chanel", null, 2010 },
                    { new Guid("22000000-0000-0000-0000-000000000002"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The iconic floral aldehyde that redefined femininity and luxury perfumery forever.", "https://example.com/chanel-no5.jpg", "No. 5", null, 1921 },
                    { new Guid("22000000-0000-0000-0000-000000000003"), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An energetic, fresh-sporty scent infused with vitality and modern masculinity.", "https://example.com/allure-homme-sport.jpg", "Allure Homme Sport", null, 2004 },
                    { new Guid("33000000-0000-0000-0000-000000000001"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A fresh aquatic scent capturing the essence of the Mediterranean sea, sun and earth.", "https://example.com/acqua-di-gio.jpg", "Acqua di Giò", null, 1996 },
                    { new Guid("33000000-0000-0000-0000-000000000002"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "An intense, smoky reinterpretation of the iconic original — deeper and more mysterious.", "https://example.com/acqua-di-gio-profumo.jpg", "Acqua di Giò Profumo", null, 2015 },
                    { new Guid("33000000-0000-0000-0000-000000000003"), new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A seductive oriental fougère for the modern man — suave, mysterious and irresistible.", "https://example.com/armani-code.jpg", "Armani Code", null, 2004 },
                    { new Guid("44000000-0000-0000-0000-000000000001"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A legendary fruity-chypre celebrating strength, vision and success.", "https://example.com/creed-aventus.jpg", "Aventus", null, 2010 },
                    { new Guid("44000000-0000-0000-0000-000000000002"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A fresh, classic green fragrance evoking the lush Irish countryside.", "https://example.com/green-irish-tweed.jpg", "Green Irish Tweed", null, 1985 },
                    { new Guid("44000000-0000-0000-0000-000000000003"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A crisp, clean alpine fragrance inspired by the purity of Swiss mountain glaciers.", "https://example.com/silver-mountain-water.jpg", "Silver Mountain Water", null, 1995 },
                    { new Guid("55000000-0000-0000-0000-000000000001"), new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A luxurious and sensual fragrance of rich, dark florals and earthy patchouli.", "https://example.com/black-orchid.jpg", "Black Orchid", null, 2006 },
                    { new Guid("55000000-0000-0000-0000-000000000002"), new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A rare and precious oud blended with sandalwood and vanilla — smoky, warm and addictive.", "https://example.com/oud-wood.jpg", "Oud Wood", null, 2007 },
                    { new Guid("55000000-0000-0000-0000-000000000003"), new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A rich, spicy and indulgent blend of tobacco, vanilla and dried fruits.", "https://example.com/tobacco-vanille.jpg", "Tobacco Vanille", null, 2007 }
                });

            migrationBuilder.InsertData(
                table: "PerfumeNotes",
                columns: new[] { "NoteId", "PerfumeId" },
                values: new object[,]
                {
                    { new Guid("aa000000-0000-0000-0000-000000000001"), new Guid("11000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000002"), new Guid("11000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("11000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("11000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000005"), new Guid("11000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("11000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("11000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("11000000-0000-0000-0000-000000000002") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("11000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("11000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("11000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("11000000-0000-0000-0000-000000000003") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("11000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("22000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("22000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000014"), new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("22000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("33000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("33000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000014"), new Guid("33000000-0000-0000-0000-000000000001") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("33000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("33000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("33000000-0000-0000-0000-000000000002") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("33000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("33000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("33000000-0000-0000-0000-000000000003") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000002"), new Guid("44000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("44000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000013"), new Guid("44000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("44000000-0000-0000-0000-000000000001") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("44000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("44000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("44000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000013"), new Guid("44000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("44000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("44000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("44000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("44000000-0000-0000-0000-000000000003") },
                    { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("44000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("55000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("55000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("55000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("55000000-0000-0000-0000-000000000001") },
                    { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("55000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("55000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000015"), new Guid("55000000-0000-0000-0000-000000000002") },
                    { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("55000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000005"), new Guid("55000000-0000-0000-0000-000000000003") },
                    { new Guid("aa000000-0000-0000-0000-000000000016"), new Guid("55000000-0000-0000-0000-000000000003") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000001"), new Guid("11000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000002"), new Guid("11000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("11000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("11000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000005"), new Guid("11000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("11000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("11000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("11000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("11000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("11000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("11000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("11000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("11000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("22000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("22000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("22000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("22000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("22000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("22000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("22000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("22000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("22000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000014"), new Guid("22000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("22000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("22000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("33000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("33000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000014"), new Guid("33000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("33000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("33000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("33000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("33000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("33000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("33000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("33000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000002"), new Guid("44000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("44000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000013"), new Guid("44000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("44000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("44000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000006"), new Guid("44000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("44000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000013"), new Guid("44000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("44000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("44000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("44000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000017"), new Guid("44000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("b54360e2-7634-49c0-9d04-629b359f635e"), new Guid("44000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000008"), new Guid("55000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("55000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("55000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000012"), new Guid("55000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("55000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("55000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000015"), new Guid("55000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000003"), new Guid("55000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000004"), new Guid("55000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000005"), new Guid("55000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000016"), new Guid("55000000-0000-0000-0000-000000000003") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000007"), new Guid("d1000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000018"), new Guid("d1000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000019"), new Guid("d1000000-0000-0000-0000-000000000001") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000009"), new Guid("d1000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000010"), new Guid("d1000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "PerfumeNotes",
                keyColumns: new[] { "NoteId", "PerfumeId" },
                keyValues: new object[] { new Guid("aa000000-0000-0000-0000-000000000011"), new Guid("d1000000-0000-0000-0000-000000000002") });

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("aa000000-0000-0000-0000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("11000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("22000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("33000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("33000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("33000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("44000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("44000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("44000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("55000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("55000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("55000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("d1000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("d1000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: new Guid("d34360e2-7634-49c0-9d04-629b359f635c"),
                column: "Description",
                value: "Luxury fashion house");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("b54360e2-7634-49c0-9d04-629b359f635e"),
                column: "Description",
                value: "Citrusy and fresh");

            migrationBuilder.UpdateData(
                table: "Notes",
                keyColumn: "Id",
                keyValue: new Guid("c54360e2-7634-49c0-9d04-629b359f635f"),
                column: "Description",
                value: "Musky and woody");

            migrationBuilder.UpdateData(
                table: "Perfumes",
                keyColumn: "Id",
                keyValue: new Guid("a54360e2-7634-49c0-9d04-629b359f635d"),
                column: "Description",
                value: "A radically fresh composition");
        }
    }
}
