using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class MasterAboutViewModel : BaseEntity
    {
        public int MasterAboutId { get; set; }

        [DataType(DataType.Text)]
        public string MasterAboutTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterAboutBreef { get; set; }

        [DataType(DataType.Text)]
        public string MasterAboutDescription { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterAboutChefImageUrl { get; set; }

        public IFormFile MasterAboutChefFile { get; set; }

        [DataType(DataType.Text)]
        public string MasterAboutChefTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterAboutChefBreef { get; set; }

        [DataType(DataType.Text)]
        public string MasterAboutDate { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterAboutImageUrl1 { get; set; }

        public IFormFile MasterAboutFile1 { get; set; }

        [DataType(DataType.ImageUrl)]
        public string MasterAboutImageUrl2 { get; set; }
        
        public IFormFile MasterAboutFile2 { get; set; }
    }
}
