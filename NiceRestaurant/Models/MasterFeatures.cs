using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class MasterFeatures : BaseEntity
    {
        public int MasterFeaturesId { get; set; }

        [DataType(DataType.Text)]
        public string MasterFeaturesIcon { get; set; }

        [DataType(DataType.Text)]
        public string MasterFeaturesTitle { get; set; }

        [DataType(DataType.Text)]
        public string MasterFeaturesBreef { get; set; }
    }
}
