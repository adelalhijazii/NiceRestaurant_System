using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterEventsImages : BaseEntity
    {
        public int MasterEventsImagesId { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterEventsImagesImageUrl { get; set; }
    }
}
