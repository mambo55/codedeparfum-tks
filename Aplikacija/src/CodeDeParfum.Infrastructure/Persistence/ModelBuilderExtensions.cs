using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CodeDeParfum.Infrastructure.Persistence;

public static class ModelBuilderExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        // =====================================================================
        // BRAND IDs
        // =====================================================================
        var diorId      = Guid.Parse("d34360e2-7634-49c0-9d04-629b359f635c");
        var versaceId   = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var chanelId    = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var armaniId    = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var creedId     = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var tomfordId   = Guid.Parse("55555555-5555-5555-5555-555555555555");

        // =====================================================================
        // PERFUME IDs
        // =====================================================================
        // Dior
        var sauvageId       = Guid.Parse("a54360e2-7634-49c0-9d04-629b359f635d");
        var diorHommeId     = Guid.Parse("d1000000-0000-0000-0000-000000000001");
        var jadoreId        = Guid.Parse("d1000000-0000-0000-0000-000000000002");
        // Versace
        var erosId          = Guid.Parse("11000000-0000-0000-0000-000000000001");
        var pourHommeId     = Guid.Parse("11000000-0000-0000-0000-000000000002");
        var dylanBlueId     = Guid.Parse("11000000-0000-0000-0000-000000000003");
        // Chanel
        var bleuChanelId    = Guid.Parse("22000000-0000-0000-0000-000000000001");
        var no5Id           = Guid.Parse("22000000-0000-0000-0000-000000000002");
        var allureId        = Guid.Parse("22000000-0000-0000-0000-000000000003");
        // Armani
        var acquaId         = Guid.Parse("33000000-0000-0000-0000-000000000001");
        var acquaProfId     = Guid.Parse("33000000-0000-0000-0000-000000000002");
        var armaniCodeId    = Guid.Parse("33000000-0000-0000-0000-000000000003");
        // Creed
        var aventusId       = Guid.Parse("44000000-0000-0000-0000-000000000001");
        var greenIrishId    = Guid.Parse("44000000-0000-0000-0000-000000000002");
        var silverMtnId     = Guid.Parse("44000000-0000-0000-0000-000000000003");
        // Tom Ford
        var blackOrchidId   = Guid.Parse("55000000-0000-0000-0000-000000000001");
        var oudWoodId       = Guid.Parse("55000000-0000-0000-0000-000000000002");
        var tobaccoId       = Guid.Parse("55000000-0000-0000-0000-000000000003");

        // =====================================================================
        // NOTE IDs
        // =====================================================================
        var bergamotId    = Guid.Parse("b54360e2-7634-49c0-9d04-629b359f635e");
        var ambroxanId    = Guid.Parse("c54360e2-7634-49c0-9d04-629b359f635f");
        var mintId        = Guid.Parse("aa000000-0000-0000-0000-000000000001");
        var appleId       = Guid.Parse("aa000000-0000-0000-0000-000000000002");
        var tonkaBeanId   = Guid.Parse("aa000000-0000-0000-0000-000000000003");
        var vanillaId     = Guid.Parse("aa000000-0000-0000-0000-000000000004");
        var vetiverID     = Guid.Parse("aa000000-0000-0000-0000-000000000005");
        var lemonId       = Guid.Parse("aa000000-0000-0000-0000-000000000006");
        var cedarId       = Guid.Parse("aa000000-0000-0000-0000-000000000007");
        var patchouliId   = Guid.Parse("aa000000-0000-0000-0000-000000000008");
        var roseId        = Guid.Parse("aa000000-0000-0000-0000-000000000009");
        var jasmineId     = Guid.Parse("aa000000-0000-0000-0000-000000000010");
        var sandalwoodId  = Guid.Parse("aa000000-0000-0000-0000-000000000011");
        var blackPepperId = Guid.Parse("aa000000-0000-0000-0000-000000000012");
        var oakmossId     = Guid.Parse("aa000000-0000-0000-0000-000000000013");
        var neroliId      = Guid.Parse("aa000000-0000-0000-0000-000000000014");
        var oudId         = Guid.Parse("aa000000-0000-0000-0000-000000000015");
        var tobaccoNoteId = Guid.Parse("aa000000-0000-0000-0000-000000000016");
        var muskId        = Guid.Parse("aa000000-0000-0000-0000-000000000017");
        var violetId      = Guid.Parse("aa000000-0000-0000-0000-000000000018");
        var irisId        = Guid.Parse("aa000000-0000-0000-0000-000000000019");

        // =====================================================================
        // BRANDS
        // =====================================================================
        modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = diorId,    Name = "Dior" },
            new Brand { Id = versaceId, Name = "Versace" },
            new Brand { Id = chanelId,  Name = "Chanel" },
            new Brand { Id = armaniId,  Name = "Giorgio Armani" },
            new Brand { Id = creedId,   Name = "Creed" },
            new Brand { Id = tomfordId, Name = "Tom Ford" }
        );

        // =====================================================================
        // NOTES
        // =====================================================================
        modelBuilder.Entity<Note>().HasData(
            // Existing
            new Note { Id = bergamotId,    Name = "Bergamot" },
            new Note { Id = ambroxanId,    Name = "Ambroxan" },
            // New notes
            new Note { Id = mintId,        Name = "Mint" },
            new Note { Id = appleId,       Name = "Apple" },
            new Note { Id = tonkaBeanId,   Name = "Tonka Bean" },
            new Note { Id = vanillaId,     Name = "Vanilla" },
            new Note { Id = vetiverID,     Name = "Vetiver" },
            new Note { Id = lemonId,       Name = "Lemon" },
            new Note { Id = cedarId,       Name = "Cedar" },
            new Note { Id = patchouliId,   Name = "Patchouli" },
            new Note { Id = roseId,        Name = "Rose" },
            new Note { Id = jasmineId,     Name = "Jasmine" },
            new Note { Id = sandalwoodId,  Name = "Sandalwood" },
            new Note { Id = blackPepperId, Name = "Black Pepper" },
            new Note { Id = oakmossId,     Name = "Oakmoss" },
            new Note { Id = neroliId,      Name = "Neroli" },
            new Note { Id = oudId,         Name = "Oud" },
            new Note { Id = tobaccoNoteId, Name = "Tobacco" },
            new Note { Id = muskId,        Name = "Musk" },
            new Note { Id = violetId,      Name = "Violet" },
            new Note { Id = irisId,        Name = "Iris" }
        );

        // =====================================================================
        // PERFUMES
        // =====================================================================
        modelBuilder.Entity<Perfume>().HasData(
            // --- DIOR ---
            new Perfume { Id = sauvageId,    Name = "Sauvage",             BrandId = diorId,    Year = 2015, Description = "A radically fresh and bold composition inspired by wide-open Southwestern spaces.",          ImageUrl = "https://example.com/sauvage.jpg" },
            new Perfume { Id = diorHommeId,  Name = "Dior Homme",          BrandId = diorId,    Year = 2005, Description = "A powdery, iris-led masculine fragrance of exceptional elegance and refinement.",            ImageUrl = "https://example.com/dior-homme.jpg" },
            new Perfume { Id = jadoreId,     Name = "J'adore",             BrandId = diorId,    Year = 1999, Description = "A luminous floral bouquet celebrating femininity, beauty and joy.",                          ImageUrl = "https://example.com/jadore.jpg" },

            // --- VERSACE ---
            new Perfume { Id = erosId,       Name = "Eros",                BrandId = versaceId, Year = 2012, Description = "An intense, masculine fragrance of seduction and power inspired by Greek mythology.",        ImageUrl = "https://example.com/versace-eros.jpg" },
            new Perfume { Id = pourHommeId,  Name = "Pour Homme",          BrandId = versaceId, Year = 2008, Description = "A fresh Mediterranean fragrance capturing the essence of the sea and Italian elegance.",     ImageUrl = "https://example.com/versace-pour-homme.jpg" },
            new Perfume { Id = dylanBlueId,  Name = "Dylan Blue",          BrandId = versaceId, Year = 2016, Description = "A bold aquatic fragrance inspired by the Versace man — strong, confident and modern.",      ImageUrl = "https://example.com/versace-dylan-blue.jpg" },

            // --- CHANEL ---
            new Perfume { Id = bleuChanelId, Name = "Bleu de Chanel",      BrandId = chanelId,  Year = 2010, Description = "A woody aromatic fragrance for the man who defies convention and forges his own path.",     ImageUrl = "https://example.com/bleu-de-chanel.jpg" },
            new Perfume { Id = no5Id,        Name = "No. 5",               BrandId = chanelId,  Year = 1921, Description = "The iconic floral aldehyde that redefined femininity and luxury perfumery forever.",         ImageUrl = "https://example.com/chanel-no5.jpg" },
            new Perfume { Id = allureId,     Name = "Allure Homme Sport",  BrandId = chanelId,  Year = 2004, Description = "An energetic, fresh-sporty scent infused with vitality and modern masculinity.",            ImageUrl = "https://example.com/allure-homme-sport.jpg" },

            // --- GIORGIO ARMANI ---
            new Perfume { Id = acquaId,      Name = "Acqua di Giò",        BrandId = armaniId,  Year = 1996, Description = "A fresh aquatic scent capturing the essence of the Mediterranean sea, sun and earth.",      ImageUrl = "https://example.com/acqua-di-gio.jpg" },
            new Perfume { Id = acquaProfId,  Name = "Acqua di Giò Profumo",BrandId = armaniId,  Year = 2015, Description = "An intense, smoky reinterpretation of the iconic original — deeper and more mysterious.",   ImageUrl = "https://example.com/acqua-di-gio-profumo.jpg" },
            new Perfume { Id = armaniCodeId, Name = "Armani Code",         BrandId = armaniId,  Year = 2004, Description = "A seductive oriental fougère for the modern man — suave, mysterious and irresistible.",     ImageUrl = "https://example.com/armani-code.jpg" },

            // --- CREED ---
            new Perfume { Id = aventusId,    Name = "Aventus",             BrandId = creedId,   Year = 2010, Description = "A legendary fruity-chypre celebrating strength, vision and success.",                       ImageUrl = "https://example.com/creed-aventus.jpg" },
            new Perfume { Id = greenIrishId, Name = "Green Irish Tweed",   BrandId = creedId,   Year = 1985, Description = "A fresh, classic green fragrance evoking the lush Irish countryside.",                      ImageUrl = "https://example.com/green-irish-tweed.jpg" },
            new Perfume { Id = silverMtnId,  Name = "Silver Mountain Water",BrandId = creedId,  Year = 1995, Description = "A crisp, clean alpine fragrance inspired by the purity of Swiss mountain glaciers.",        ImageUrl = "https://example.com/silver-mountain-water.jpg" },

            // --- TOM FORD ---
            new Perfume { Id = blackOrchidId, Name = "Black Orchid",       BrandId = tomfordId, Year = 2006, Description = "A luxurious and sensual fragrance of rich, dark florals and earthy patchouli.",             ImageUrl = "https://example.com/black-orchid.jpg" },
            new Perfume { Id = oudWoodId,     Name = "Oud Wood",           BrandId = tomfordId, Year = 2007, Description = "A rare and precious oud blended with sandalwood and vanilla — smoky, warm and addictive.",  ImageUrl = "https://example.com/oud-wood.jpg" },
            new Perfume { Id = tobaccoId,     Name = "Tobacco Vanille",    BrandId = tomfordId, Year = 2007, Description = "A rich, spicy and indulgent blend of tobacco, vanilla and dried fruits.",                   ImageUrl = "https://example.com/tobacco-vanille.jpg" }
        );

        // =====================================================================
        // PERFUME — NOTE ASSOCIATIONS
        // =====================================================================
        modelBuilder.Entity<PerfumeNote>().HasData(
            // Dior Sauvage
            new PerfumeNote { PerfumeId = sauvageId,     NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = sauvageId,     NoteId = ambroxanId, Category = NoteCategory.Base },
            // Dior Homme
            new PerfumeNote { PerfumeId = diorHommeId,   NoteId = irisId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = diorHommeId,   NoteId = violetId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = diorHommeId,   NoteId = cedarId, Category = NoteCategory.Middle },
            // J'adore
            new PerfumeNote { PerfumeId = jadoreId,      NoteId = roseId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = jadoreId,      NoteId = jasmineId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = jadoreId,      NoteId = sandalwoodId, Category = NoteCategory.Base },

            // Versace Eros
            new PerfumeNote { PerfumeId = erosId,        NoteId = mintId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = erosId,        NoteId = appleId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = erosId,        NoteId = tonkaBeanId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = erosId,        NoteId = vanillaId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = erosId,        NoteId = vetiverID, Category = NoteCategory.Base },
            // Versace Pour Homme
            new PerfumeNote { PerfumeId = pourHommeId,   NoteId = lemonId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = pourHommeId,   NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = pourHommeId,   NoteId = cedarId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = pourHommeId,   NoteId = muskId, Category = NoteCategory.Base },
            // Versace Dylan Blue
            new PerfumeNote { PerfumeId = dylanBlueId,   NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = dylanBlueId,   NoteId = violetId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = dylanBlueId,   NoteId = patchouliId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = dylanBlueId,   NoteId = muskId, Category = NoteCategory.Base },

            // Bleu de Chanel
            new PerfumeNote { PerfumeId = bleuChanelId,  NoteId = lemonId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = bleuChanelId,  NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = bleuChanelId,  NoteId = sandalwoodId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = bleuChanelId,  NoteId = cedarId, Category = NoteCategory.Middle },
            // Chanel No.5
            new PerfumeNote { PerfumeId = no5Id,         NoteId = roseId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = no5Id,         NoteId = jasmineId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = no5Id,         NoteId = sandalwoodId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = no5Id,         NoteId = vanillaId, Category = NoteCategory.Base },
            // Allure Homme Sport
            new PerfumeNote { PerfumeId = allureId,      NoteId = neroliId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = allureId,      NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = allureId,      NoteId = cedarId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = allureId,      NoteId = muskId, Category = NoteCategory.Base },

            // Acqua di Giò
            new PerfumeNote { PerfumeId = acquaId,       NoteId = neroliId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = acquaId,       NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = acquaId,       NoteId = jasmineId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = acquaId,       NoteId = cedarId, Category = NoteCategory.Middle },
            // Acqua di Giò Profumo
            new PerfumeNote { PerfumeId = acquaProfId,   NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = acquaProfId,   NoteId = blackPepperId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = acquaProfId,   NoteId = patchouliId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = acquaProfId,   NoteId = muskId, Category = NoteCategory.Base },
            // Armani Code
            new PerfumeNote { PerfumeId = armaniCodeId,  NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = armaniCodeId,  NoteId = lemonId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = armaniCodeId,  NoteId = tonkaBeanId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = armaniCodeId,  NoteId = sandalwoodId, Category = NoteCategory.Base },

            // Creed Aventus
            new PerfumeNote { PerfumeId = aventusId,     NoteId = blackPepperId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = aventusId,     NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = aventusId,     NoteId = appleId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = aventusId,     NoteId = oakmossId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = aventusId,     NoteId = muskId, Category = NoteCategory.Base },
            // Green Irish Tweed
            new PerfumeNote { PerfumeId = greenIrishId,  NoteId = lemonId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = greenIrishId,  NoteId = violetId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = greenIrishId,  NoteId = sandalwoodId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = greenIrishId,  NoteId = oakmossId, Category = NoteCategory.Base },
            // Silver Mountain Water
            new PerfumeNote { PerfumeId = silverMtnId,   NoteId = bergamotId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = silverMtnId,   NoteId = blackPepperId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = silverMtnId,   NoteId = cedarId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = silverMtnId,   NoteId = muskId, Category = NoteCategory.Base },

            // Tom Ford Black Orchid
            new PerfumeNote { PerfumeId = blackOrchidId, NoteId = blackPepperId, Category = NoteCategory.Top },
            new PerfumeNote { PerfumeId = blackOrchidId, NoteId = roseId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = blackOrchidId, NoteId = sandalwoodId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = blackOrchidId, NoteId = vanillaId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = blackOrchidId, NoteId = patchouliId, Category = NoteCategory.Base },
            // Oud Wood
            new PerfumeNote { PerfumeId = oudWoodId,     NoteId = oudId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = oudWoodId,     NoteId = sandalwoodId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = oudWoodId,     NoteId = vanillaId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = oudWoodId,     NoteId = cedarId, Category = NoteCategory.Middle },
            // Tobacco Vanille
            new PerfumeNote { PerfumeId = tobaccoId,     NoteId = tobaccoNoteId, Category = NoteCategory.Middle },
            new PerfumeNote { PerfumeId = tobaccoId,     NoteId = vanillaId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = tobaccoId,     NoteId = tonkaBeanId, Category = NoteCategory.Base },
            new PerfumeNote { PerfumeId = tobaccoId,     NoteId = vetiverID, Category = NoteCategory.Base }
        );
    }
}

