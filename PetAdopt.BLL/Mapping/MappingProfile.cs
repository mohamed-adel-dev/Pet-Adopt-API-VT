using AutoMapper;
using PetAdopt.BLL.DTOs.AdoptionRequest;
using PetAdopt.BLL.DTOs.Favorite;
using PetAdopt.BLL.DTOs.Pet;
using PetAdopt.BLL.DTOs.Review;
using PetAdopt.BLL.DTOs.User;
using PetAdopt.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserResponseDto>();
            CreateMap<RegisterDto, User>();

            // Pet mappings
            CreateMap<Pet, PetResponseDto>()
                .ForMember(dest => dest.OwnerName,
                    opt => opt.MapFrom(src => src.Owner.FullName));

            CreateMap<CreatePetDto, Pet>();
            CreateMap<UpdatePetDto, Pet>();

            // AdoptionRequest mappings
            CreateMap<AdoptionRequest, AdoptionRequestResponseDto>()
                .ForMember(dest => dest.AdopterName,
                    opt => opt.MapFrom(src => src.Adopter.FullName))
                .ForMember(dest => dest.PetName,
                    opt => opt.MapFrom(src => src.Pet.Name));

            CreateMap<CreateAdoptionRequestDto, AdoptionRequest>();

            // Favorite mappings
            CreateMap<Favorite, FavoriteResponseDto>()
                .ForMember(dest => dest.PetName,
                    opt => opt.MapFrom(src => src.Pet.Name))
                .ForMember(dest => dest.PetImageUrl,
                    opt => opt.MapFrom(src => src.Pet.ImageUrl))
                .ForMember(dest => dest.PetStatus,
                    opt => opt.MapFrom(src => src.Pet.Status));

            // Review mappings
            CreateMap<Review, ReviewResponseDto>()
                .ForMember(dest => dest.ReviewerName,
                    opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.PetName,
                    opt => opt.MapFrom(src => src.Pet.Name));

            CreateMap<CreateReviewDto, Review>();
        }
    }
}
