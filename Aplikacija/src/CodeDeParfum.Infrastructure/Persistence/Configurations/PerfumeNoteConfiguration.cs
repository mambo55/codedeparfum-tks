using CodeDeParfum.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeDeParfum.Infrastructure.Persistence.Configurations;

public class PerfumeNoteConfiguration : IEntityTypeConfiguration<PerfumeNote>
{
    public void Configure(EntityTypeBuilder<PerfumeNote> builder)
    {
        builder.HasKey(pn => new { pn.PerfumeId, pn.NoteId });

        builder.HasOne(pn => pn.Perfume)
            .WithMany(p => p.PerfumeNotes)
            .HasForeignKey(pn => pn.PerfumeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pn => pn.Note)
            .WithMany(n => n.PerfumeNotes)
            .HasForeignKey(pn => pn.NoteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}