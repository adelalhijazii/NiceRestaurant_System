using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Models
{
    public class SystemSetting : BaseEntity
    {
        public int SystemSettingId { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingLogoImageUrl { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingTitle { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingBreef { get; set; }

        [DataType(DataType.MultilineText)]
        public string SystemSettingDescription { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingOpenDate { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingBookTableUrl { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingMenuUrl { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingSocialMedium { get; set; }

        [DataType(DataType.Text)]
        public string SystemSettingCopyRight { get; set; }
    }
}
