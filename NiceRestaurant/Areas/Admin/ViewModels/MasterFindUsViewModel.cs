using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterFindUsViewModel : BaseEntity
    {
        public int MasterFindUsId { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsOurLocationIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsOurLocationDescription { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsReservationsIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsReservationsDescription { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsHoursIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsHoursDescription { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsMakeReservationUrl { get; set; }

        [DataType(DataType.Text)]
        public string MasterFindUsContactUsUrl { get; set; }
    }
}
