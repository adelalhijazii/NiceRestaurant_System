using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterBookTable : BaseEntity
    {
        public int MasterBookTableId { get; set; }

        [DataType(DataType.Text)]
        public string MasterBookTableOpeningHoursIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterBookTableOpeningHoursDescription { get; set; }

        [DataType(DataType.Text)]
        public string MasterBookTableLocationIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterBookTableLocationDescription { get; set; }

        [DataType(DataType.Text)]
        public string MasterBookTableCallUsIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterBookTableCallUsDescription { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterBookTableImageUrl { get; set; }
    }
}
