using AutoMapper;
using ImageCart.Data;
using ImageCart.DTO;
using ImageCart.Model;
using ImageCart.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ImageCart.Service
{
    public class ImageCartService: IImageCart
    {
        ApplicationDbContext db;
        IMapper mapper;
        private readonly IWebHostEnvironment env;
        public ImageCartService(ApplicationDbContext db , IWebHostEnvironment env, IMapper mapper) 
        {
            this.db = db;
            this.env = env;
            this.mapper = mapper;
        }

        public void AddImage(AddImageDTO img)
        {

                string path = env.WebRootPath;
                string filePath = "uploads/" +img.Images.FileName;
                string fullPath = Path.Combine(path, filePath);
                UploadDocument(img.Images, fullPath);

                var data = new Image()
                {
                    ImageName = img.ImageName,
                    Images = filePath
                };
                db.Images.Add(data);
                db.SaveChanges();

        }
        public void UploadDocument(IFormFile file, string fullPath)
        {
            if(file!=null && file.Length>0)
            {
                using(var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
            }
        }

        public List<FetchImageDTO> GetAllImages()
        {
            var data = db.Images.Where(x=>x.isDeleted==0).ToList();
            var mapperdata = mapper.Map<List<FetchImageDTO>>(data);
            return mapperdata;
        }
    }
}
