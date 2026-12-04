using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NiceRestaurant.Areas.Admin.ViewModels;
using NiceRestaurant.Models;
using NiceRestaurant.Models.Repository;

namespace NiceRestaurant.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class SystemSettingController : Controller
    {
        public IRepository<SystemSetting> SystemSetting { get; }

        public UserManager<AppUser> UserManager { get; }

        public SystemSettingController(IRepository<SystemSetting> _masterSystemSetting, UserManager<AppUser> _userManager)
        {
            SystemSetting = _masterSystemSetting;
            UserManager = _userManager;
        }

        public ActionResult Index()
        {
            var data = SystemSetting.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = SystemSetting.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            SystemSetting.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SystemSettingViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new SystemSetting
                {
                    SystemSettingId = collection.SystemSettingId,
                    SystemSettingLogoImageUrl = collection.SystemSettingLogoImageUrl,
                    SystemSettingTitle = collection.SystemSettingTitle,
                    SystemSettingBreef = collection.SystemSettingBreef,
                    SystemSettingDescription = collection.SystemSettingDescription,
                    SystemSettingOpenDate = collection.SystemSettingOpenDate,
                    SystemSettingBookTableUrl = collection.SystemSettingBookTableUrl,
                    SystemSettingMenuUrl = collection.SystemSettingMenuUrl,
                    SystemSettingSocialMedium = collection.SystemSettingSocialMedium,
                    SystemSettingCopyRight = collection.SystemSettingCopyRight,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                SystemSetting.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = SystemSetting.Find(id);
            SystemSettingViewModel systemsettingmodel = new SystemSettingViewModel();
            systemsettingmodel.SystemSettingId = data.SystemSettingId;
            systemsettingmodel.SystemSettingLogoImageUrl = data.SystemSettingLogoImageUrl;
            systemsettingmodel.SystemSettingTitle = data.SystemSettingTitle;
            systemsettingmodel.SystemSettingBreef = data.SystemSettingBreef;
            systemsettingmodel.SystemSettingDescription = data.SystemSettingDescription;
            systemsettingmodel.SystemSettingOpenDate = data.SystemSettingOpenDate;
            systemsettingmodel.SystemSettingBookTableUrl = data.SystemSettingBookTableUrl;
            systemsettingmodel.SystemSettingMenuUrl = data.SystemSettingMenuUrl;
            systemsettingmodel.SystemSettingSocialMedium = data.SystemSettingSocialMedium;
            systemsettingmodel.SystemSettingCopyRight = data.SystemSettingCopyRight;
            systemsettingmodel.CreateUser = data.CreateUser;
            systemsettingmodel.CreateDate = data.CreateDate;
            return View(systemsettingmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, SystemSettingViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new SystemSetting
                {
                    SystemSettingId = collection.SystemSettingId,
                    SystemSettingLogoImageUrl = collection.SystemSettingLogoImageUrl,
                    SystemSettingTitle = collection.SystemSettingTitle,
                    SystemSettingBreef = collection.SystemSettingBreef,
                    SystemSettingDescription = collection.SystemSettingDescription,
                    SystemSettingOpenDate = collection.SystemSettingOpenDate,
                    SystemSettingBookTableUrl = collection.SystemSettingBookTableUrl,
                    SystemSettingMenuUrl = collection.SystemSettingMenuUrl,
                    SystemSettingSocialMedium = collection.SystemSettingSocialMedium,
                    SystemSettingCopyRight = collection.SystemSettingCopyRight,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                SystemSetting.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            SystemSetting.Delete(Delete, new Models.SystemSetting { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
