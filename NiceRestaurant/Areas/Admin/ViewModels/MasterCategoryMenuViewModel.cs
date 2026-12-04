using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterCategoryMenuViewModel : BaseEntity
    {
        public int MasterCategoryMenuId { get; set; }

        [DataType(DataType.Text)]
        public string MasterCategoryMenuName { get; set; }
    }
}
