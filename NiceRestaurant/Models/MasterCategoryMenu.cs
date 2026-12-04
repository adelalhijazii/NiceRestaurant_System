using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterCategoryMenu : BaseEntity
    {
        public int MasterCategoryMenuId { get; set; }

        [DataType(DataType.Text)]
        public string MasterCategoryMenuName { get; set; }
    }
}
