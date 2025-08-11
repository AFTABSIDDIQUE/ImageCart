using ImageCart.DTO;
using ImageCart.Model;

namespace ImageCart.Repository
{
    public interface IImageCart
    {
        public void AddImage(AddImageDTO img);
        List<FetchImageDTO> GetAllImages();
    }
}
