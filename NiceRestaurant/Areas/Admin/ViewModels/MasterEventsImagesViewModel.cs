using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterEventsImagesViewModel : BaseEntity
    {
        public int MasterEventsImagesId { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterEventsImagesImageUrl { get; set; }

        public IFormFile MasterEventsImagesFile { get; set; }
    }
}
