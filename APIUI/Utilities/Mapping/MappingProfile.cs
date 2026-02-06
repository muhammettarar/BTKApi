using AutoMapper;
using Entities.DataTransferObjects;
using Entities.Models;

namespace APIUI.Utilities.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookDtoForUpdate>().ReverseMap();
            CreateMap<Book, BookDto>().ReverseMap();
        }
    }
}