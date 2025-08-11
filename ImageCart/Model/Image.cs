using System.ComponentModel.DataAnnotations;

namespace ImageCart.Model
{
    public class Image
    {
        [Key]
        public int ImageId { get; set; }
        public string ImageName { get; set; }
        public string Images { get; set; }
        public byte isDeleted { get; set; }
    }
}
