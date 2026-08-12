using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Domain.Entities;

namespace CodeDeParfum.Application.Mappings;

public class PerfumeMappingProfile : Profile
{
    public PerfumeMappingProfile()
    {

        CreateMap<Perfume, PerfumeDto>()
            .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.BrandId))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
            .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.PerfumeNotes))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Reviews.Any() ? Math.Round(src.Reviews.Average(r => r.Rating), 1) : 0.0));

        CreateMap<Brand, BrandDto>();

        CreateMap<Note, NoteDto>();

        CreateMap<PerfumeNote, PerfumeNoteDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Note.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Note.Name))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.ToString()));

        CreateMap<Collection, CollectionItemDto>()
            .ForMember(dest => dest.PerfumeId, opt => opt.MapFrom(src => src.PerfumeId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Perfume.Name))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Perfume.Brand.Name))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Perfume.ImageUrl))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<PerfumeSuggestion, PerfumeSuggestionDto>();

        CreateMap<ReviewReport, ReportDto>()
            .ForMember(dest => dest.ReviewComment, opt => opt.MapFrom(src => src.Review != null ? src.Review.Comment : "Obrisano"));

        CreateMap<BanRequest, BanRequestDto>();
    }
}