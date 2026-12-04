using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class TransactionBookTableViewModel : BaseEntity
    {
        public int TransactionBookTableId { get; set; }

        [DataType(DataType.Text)]
        public string TransactionBookTableName { get; set; }

        [DataType(DataType.EmailAddress)]
        public string TransactionBookTableEmail { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string TransactionBookTableMobileNumber { get; set; }

        [DataType(DataType.Text)]
        public string TransactionBookTableNumberOfGuests { get; set; }

        [DataType(DataType.Date)]
        public DateTime TransactionBookTableDate { get; set; }

        [DataType(DataType.Time)]
        public DateTime TransactionBookTableTime { get; set; }

        [DataType(DataType.MultilineText)]
        public string TransactionBookTableSpecialRequests { get; set; }
    }
}
