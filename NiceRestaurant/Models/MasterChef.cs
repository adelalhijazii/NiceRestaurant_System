using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterChef : BaseEntity
    {
        public int MasterChefId { get; set; }

        [DataType(DataType.Text)]
        public string MasterChefTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterChefBreef { get; set; }

        [DataType(DataType.MultilineText)]
        public string MasterChefDescription { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterChefImageUrl { get; set; }
    }
}
