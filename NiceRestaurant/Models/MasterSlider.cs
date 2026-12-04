using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterSlider : BaseEntity
    {
        public int MasterSliderId { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterSliderImageUrl { get; set; }
    }
}
