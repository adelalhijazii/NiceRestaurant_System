using NiceRestaurant.Models;
using System.ComponentModel.DataAnnotations;

namespace NiceRestaurant.Areas.Admin.ViewModels
{
    public class SystemSettingViewModel : BaseEntity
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
