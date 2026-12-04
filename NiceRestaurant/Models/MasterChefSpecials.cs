using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterChefSpecials : BaseEntity
    {
        public int MasterChefSpecialsId { get; set; }

        [DataType(DataType.Text)]
        public string MasterChefSpecialsTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterChefSpecialsBreef { get; set; }

        [DataType(DataType.Text)]
        public string MasterChefSpecialsPrice { get; set; }

        [DataType(DataType.Text)]
        public string MasterChefSpecialsNote { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterChefSpecialsImageUrl { get; set; }
    }
}
