using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterCountingViewModel : BaseEntity
    {
        public int MasterCountingId { get; set; }

        [DataType(DataType.Text)]
        public string MasterCountingYearsExperience { get; set; }

        [DataType(DataType.Text)]
        public string MasterCountingExpertChefs { get; set; }

        [DataType(DataType.Text)]
        public string MasterCountingCulinaryAwards { get; set; }

        [DataType(DataType.Text)]
        public string MasterCountingHappyCustomers { get; set; }
    }
}
