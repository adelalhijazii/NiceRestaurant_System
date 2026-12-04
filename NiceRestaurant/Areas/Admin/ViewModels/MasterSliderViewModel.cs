using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterSliderViewModel : BaseEntity
    {
        public int MasterSliderId { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterSliderImageUrl { get; set; }

        public IFormFile MasterSliderFile { get; set; }
    }
}
