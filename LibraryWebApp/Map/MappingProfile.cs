using AutoMapper;
using LibraryWebApp.Models;
using LibraryWebCode.Dtos;
using LibraryWebCode.enums;
using LibraryWebCode.Models;

namespace LibraryWebApp.Map;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Book, BookCreateViewModel>()
            .ForMember(dest => dest.AuthorFullName, opt => opt.MapFrom(src => src.Author.FullName))
            .ForMember(dest => dest.AuthorBiography, opt => opt.MapFrom(src => src.Author.Biography))
            .ForMember(dest => dest.AuthorDateOfBirth, opt => opt.MapFrom(src => src.Author.DateOfBirth))
            .ForMember(dest => dest.AuthorNationality, opt => opt.MapFrom(src => src.Author.Nationality))
            .ForMember(dest => dest.PublisherName, opt => opt.MapFrom(src => src.Publisher.Name))
            .ForMember(dest => dest.PublisherAddress, opt => opt.MapFrom(src => src.Publisher.Address))
            .ForMember(dest => dest.PublisherWebsite, opt => opt.MapFrom(src => src.Publisher.Website))
            .ForMember(dest => dest.PublisherContactEmail, opt => opt.MapFrom(src => src.Publisher.Email))
            .ForMember(dest => dest.Genre, opt => opt.MapFrom(src => src.Genre.ToString()))
            .ReverseMap()
            .ForMember(dest => dest.Genre, opt => opt.MapFrom(src => ParseGenre(src.Genre)))
            .ForMember(dest => dest.Author, opt => opt.Ignore())
            .ForMember(dest => dest.Publisher, opt => opt.Ignore());


        CreateMap<Book, BookDisplayDto>()
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.FullName))
            .ForMember(dest => dest.AuthorBiography, opt => opt.MapFrom(src => src.Author.Biography))
            .ForMember(dest => dest.AuthorNationality, opt => opt.MapFrom(src => src.Author.Nationality))
            .ForMember(dest => dest.PublisherName, opt => opt.MapFrom(src => src.Publisher.Name))
            .ForMember(dest => dest.PublisherAddress, opt => opt.MapFrom(src => src.Publisher.Address))
            .ForMember(dest => dest.PublisherWebsite, opt => opt.MapFrom(src => src.Publisher.Website))
            .ForMember(dest => dest.PublisherEmail, opt => opt.MapFrom(src => src.Publisher.Email))
            .ForMember(dest => dest.Genre, opt => opt.MapFrom(src => src.Genre.ToString()));

        CreateMap<BookCreateViewModel, Author>()
           .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.AuthorFullName))
           .ForMember(dest => dest.Biography, opt => opt.MapFrom(src => src.AuthorBiography))
           .ForMember(dest => dest.Nationality, opt => opt.MapFrom(src => src.AuthorNationality))
           .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.AuthorDateOfBirth));

        CreateMap<BookCreateViewModel, Publisher>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PublisherName))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.PublisherAddress))
            .ForMember(dest => dest.Website, opt => opt.MapFrom(src => src.PublisherWebsite))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.PublisherContactEmail));
    }

    private static Genre ParseGenre(string? genre)
    {
        return Enum.Parse<Genre>(genre!, true);
    }
}