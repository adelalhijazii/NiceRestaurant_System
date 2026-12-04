using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterUpcomingEventsViewModel : BaseEntity
    {
        public int MasterUpcomingEventsId { get; set; }

        [DataType(DataType.Text)]
        public string MasterUpcomingEventsTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterUpcomingEventsBreef { get; set; }

        [DataType(DataType.MultilineText)]
        public string MasterUpcomingEventsDescription { get; set; }

        [DataType(DataType.Text)]
        public string MasterUpcomingEventsUrl { get; set; }

        [DataType(DataType.Text)]
        public string MasterUpcomingEventsDate { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterUpcomingEventsImageUrl { get; set; }

        public IFormFile MasterUpcomingEventsFile { get; set; }
    }
}
