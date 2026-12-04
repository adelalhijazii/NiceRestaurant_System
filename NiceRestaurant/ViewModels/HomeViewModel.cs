using NiceRestaurant.Models;

namespace NiceRestaurant.ViewModels
{
    public class HomeViewModel
    {
        public MasterAbout About { get; set; }

        public MasterAboutUs AboutUs { get; set; }

        public MasterContactUs Contactus { get; set; }

        public IList<MasterMenu> ListMenu { get; set; }

        public IList<MasterSlider> ListSlider { get; set; }

        public MasterFindUs FindUs { get; set; }
        
        public MasterBookTable BookTable { get; set; }

        public MasterContactUsInformation ContactUsInformation1 { get; set; }

        public MasterContactUsInformation ContactUsInformation2 { get; set; }

        public MasterContactUsInformation ContactUsInformation3 { get; set; }

        public IList<MasterOurServices> ListOurServices { get; set; }

        public IList<MasterSocialMedium> ListSocialMedium { get; set; }

        public IList<MasterUsefullLinks> ListUsefullLinks { get; set; }

        public IList<MasterFeatures> ListFeatures { get; set; }

        public MasterCounting Counting { get; set; }

        public IList<MasterWhatPeopleSay> ListWhatPeopleSay { get; set; }

        public IList<MasterUpcomingEvents> ListUpcomingEvents { get; set; }

        public IList<MasterChef> ListChef { get; set; }

        public IList<MasterChefSpecials> ListChefSpecials { get; set; }

        public IList<MasterItemMenu> ListItemMenu { get; set; }

        public IList<MasterCategoryMenu> ListCategoryMenu { get; set; }

        public IList<MasterEvents> ListEvents { get; set; }

        public IList<MasterEventsImages> ListEventsImages { get; set; }

        public SystemSetting Setting { get; set; }

        public TransactionContactUs ContactUs { get; set; }

        public TransactionBookTable BookATable { get; set; }
    }
}
