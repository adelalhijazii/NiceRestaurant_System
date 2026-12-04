using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NiceRestaurant.Models;
using NiceRestaurant.Models.Repository;
using NiceRestaurant.ViewModels;

namespace NiceRestaurant.Controllers
{
    public class HomeController : Controller
    {
        public HomeController(IRepository<MasterAbout> _masterAbout, IRepository<MasterAboutUs> _masterAboutUs,
            IRepository<MasterContactUs> _masterContactUs, IRepository<MasterContactUsInformation> _masterContactUsInformation,
            IRepository<MasterMenu> _masterMenu, IRepository<MasterSlider> _masterSlider, IRepository<MasterFindUs> _masterFindUs,
            IRepository<MasterBookTable> _masterBookTable, IRepository<MasterCounting> _masterCounting, IRepository<MasterFeatures> _masterFeatures,
            IRepository<MasterOurServices> _masterOurServices, IRepository<MasterSocialMedium> _masterSocialMedium, IRepository<MasterUsefullLinks> _masterUsefullLinks,
            IRepository<MasterCategoryMenu> _masterCategoryMenu, IRepository<MasterItemMenu> _masterItemMenu,
            IRepository<MasterWhatPeopleSay> _masterWhatPeopleSay, IRepository<MasterUpcomingEvents> _masterUpcomingEvents,
            IRepository<MasterChef> _masterChef, IRepository<MasterChefSpecials> _masterChefSpecials,
            IRepository<MasterEvents> _masterEvents, IRepository<MasterEventsImages> _masterEventsImages, IRepository<SystemSetting> _systemSetting, 
            IRepository<TransactionContactUs> _transactionContactUs, IRepository<TransactionBookTable> _transactionBookTable)
        {
            MasterAbout = _masterAbout;
            MasterAboutUs = _masterAboutUs;
            MasterContactUs = _masterContactUs;
            MasterContactUsInformation = _masterContactUsInformation;
            MasterMenu = _masterMenu;
            MasterSlider = _masterSlider;
            MasterFindUs = _masterFindUs;
            MasterBookTable = _masterBookTable;
            MasterCounting = _masterCounting;
            MasterFeatures = _masterFeatures;
            MasterOurServices = _masterOurServices;
            MasterSocialMedium = _masterSocialMedium;
            MasterUsefullLinks = _masterUsefullLinks;
            MasterWhatPeopleSay = _masterWhatPeopleSay;
            MasterUpcomingEvents = _masterUpcomingEvents;
            MasterChef = _masterChef;
            MasterChefSpecials = _masterChefSpecials;
            MasterEvents = _masterEvents;
            MasterEventsImages = _masterEventsImages;
            MasterCategoryMenu = _masterCategoryMenu;
            MasterItemMenu = _masterItemMenu;
            SystemSetting = _systemSetting;
            TransactionContactUs = _transactionContactUs;
            TransactionBookTable = _transactionBookTable;
        }

        public IRepository<MasterAbout> MasterAbout { get; }
        public IRepository<MasterAboutUs> MasterAboutUs { get; }
        public IRepository<MasterContactUs> MasterContactUs { get; }
        public IRepository<MasterContactUsInformation> MasterContactUsInformation { get; }
        public IRepository<MasterMenu> MasterMenu { get; }
        public IRepository<MasterSlider> MasterSlider { get; }
        public IRepository<MasterFindUs> MasterFindUs { get; }
        public IRepository<MasterBookTable> MasterBookTable { get; }
        public IRepository<MasterCounting> MasterCounting { get; }
        public IRepository<MasterFeatures> MasterFeatures { get; }
        public IRepository<MasterOurServices> MasterOurServices { get; }
        public IRepository<MasterCategoryMenu> MasterCategoryMenu { get; }
        public IRepository<MasterItemMenu> MasterItemMenu { get; }
        public IRepository<MasterSocialMedium> MasterSocialMedium { get; }
        public IRepository<MasterUsefullLinks> MasterUsefullLinks { get; }
        public IRepository<MasterWhatPeopleSay> MasterWhatPeopleSay { get; }
        public IRepository<MasterUpcomingEvents> MasterUpcomingEvents { get; }
        public IRepository<MasterChef> MasterChef { get; }
        public IRepository<MasterChefSpecials> MasterChefSpecials { get; }
        public IRepository<MasterEvents> MasterEvents { get; }
        public IRepository<MasterEventsImages> MasterEventsImages { get; }
        public IRepository<SystemSetting> SystemSetting { get; }
        public IRepository<TransactionContactUs> TransactionContactUs { get; }
        public IRepository<TransactionBookTable> TransactionBookTable { get; }
        
        public IActionResult Index()
        {
            HomeViewModel obj = new HomeViewModel();

            obj.About = MasterAbout.Find(1);
            obj.FindUs = MasterFindUs.Find(1);
            obj.AboutUs = MasterAboutUs.Find(1);
            obj.Counting = MasterCounting.Find(1);
            obj.Contactus = MasterContactUs.Find(1);
            obj.BookTable = MasterBookTable.Find(1);
            obj.ContactUsInformation1 = MasterContactUsInformation.Find(1);
            obj.ContactUsInformation2 = MasterContactUsInformation.Find(2);
            obj.ContactUsInformation3 = MasterContactUsInformation.Find(3);
            obj.ListChef = MasterChef.ViewFromClient().ToList();
            obj.ListMenu = MasterMenu.ViewFromClient().ToList();
            obj.ListEvents = MasterEvents.ViewFromClient().ToList();
            obj.ListSlider = MasterSlider.ViewFromClient().ToList();
            obj.ListFeatures = MasterFeatures.ViewFromClient().ToList();
            obj.ListItemMenu = MasterItemMenu.ViewFromClient().ToList();
            obj.ListOurServices = MasterOurServices.ViewFromClient().ToList();
            obj.ListEventsImages = MasterEventsImages.ViewFromClient().ToList();
            obj.ListCategoryMenu = MasterCategoryMenu.ViewFromClient().ToList();
            obj.ListUsefullLinks = MasterUsefullLinks.ViewFromClient().ToList();
            obj.ListSocialMedium = MasterSocialMedium.ViewFromClient().ToList();
            obj.ListChefSpecials = MasterChefSpecials.ViewFromClient().ToList();
            obj.ListWhatPeopleSay = MasterWhatPeopleSay.ViewFromClient().ToList();
            obj.ListUpcomingEvents = MasterUpcomingEvents.ViewFromClient().ToList();

            obj.Setting = SystemSetting.Find(1);
            return View(obj);
        }

        [HttpPost]
        public IActionResult ContactUs(HomeViewModel data)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.message = "Failed";
                return RedirectToAction("ContactUs", "Home");
            }

            TransactionContactUs.Add(data.ContactUs);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult BookATable(HomeViewModel data)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.message = "Failed";
                return RedirectToAction("BookTable", "Home");
            }

            TransactionBookTable.Add(data.BookATable);
            return RedirectToAction("Index", "Home");
        }
    }
}
