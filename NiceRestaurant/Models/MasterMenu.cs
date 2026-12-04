using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterMenu : BaseEntity
    {
        public int MasterMenuId { get; set; }

        [DataType(DataType.Text)]
        public string MasterMenuName { get; set; }

        public string MasterMenuUrl { get; set; }
    }
}
