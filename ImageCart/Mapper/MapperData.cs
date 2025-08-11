using AutoMapper;
using ImageCart.DTO;
using ImageCart.Model;

namespace ImageCart.Mapper
{
    public class MapperData:Profile
    {
        public MapperData()
        {
            CreateMap<Image,FetchImageDTO>().ReverseMap();
        }
    }
}
