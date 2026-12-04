using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterAboutUs : BaseEntity
    {
        public int MasterAboutUsId { get; set; }

        [DataType(DataType.Text)]
        public string MasterAboutUsTitle { get; set; }

        [DataType(DataType.MultilineText)]
        public string MasterAboutUsDescription { get; set; }
    }
}
