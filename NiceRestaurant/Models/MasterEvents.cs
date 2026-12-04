using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterEvents : BaseEntity
    {
        public int MasterEventsId { get; set; }

        [DataType(DataType.Text)]
        public string MasterEventsIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterEventsTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterEventsBreef { get; set; }

        [DataType(DataType.MultilineText)]
        public string MasterEventsDescription { get; set; }
    }
}
