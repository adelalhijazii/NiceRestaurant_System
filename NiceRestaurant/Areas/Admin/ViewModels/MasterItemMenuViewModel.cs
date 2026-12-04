using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterItemMenuViewModel : BaseEntity
    {
        public int MasterItemMenuId { get; set; }

        public int MasterCategoryMenuId { get; set; }

        public MasterCategoryMenu MasterCategoryMenu { get; set; }

        [DataType(DataType.Text)]
        public string MasterItemMenuTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterItemMenuBreef { get; set; }

        [DataType(DataType.Text)]
        public string MasterItemMenuDescription { get; set; }

        [DataType(DataType.Text)]
        public string MasterItemMenuPrice { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterItemMenuImageUrl { get; set; }

        public IFormFile MasterItemMenuFile { get; set; }
    }
}
