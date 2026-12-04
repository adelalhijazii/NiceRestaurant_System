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
    public class MasterCategoryMenuController : Controller
    {
        public IRepository<MasterCategoryMenu> MasterCategoryMenu { get; }

        public UserManager<AppUser> UserManager { get; }

        public MasterCategoryMenuController(IRepository<MasterCategoryMenu> _masterCategoryMenu, UserManager<AppUser> _userManager)
        {
            MasterCategoryMenu = _masterCategoryMenu;
            UserManager = _userManager;
        }

        public ActionResult Index()
        {
            var data = MasterCategoryMenu.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterCategoryMenu.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterCategoryMenu.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterCategoryMenuViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterCategoryMenu
                {
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterCategoryMenuName = collection.MasterCategoryMenuName,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterCategoryMenu.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterCategoryMenu.Find(id);
            MasterCategoryMenuViewModel categorymenumodel = new MasterCategoryMenuViewModel();
            categorymenumodel.MasterCategoryMenuId = data.MasterCategoryMenuId;
            categorymenumodel.MasterCategoryMenuName = data.MasterCategoryMenuName;
            categorymenumodel.CreateUser = data.CreateUser;
            categorymenumodel.CreateDate = data.CreateDate;
            return View(categorymenumodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterCategoryMenuViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterCategoryMenu
                {
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterCategoryMenuName = collection.MasterCategoryMenuName,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterCategoryMenu.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterCategoryMenu.Delete(Delete, new Models.MasterCategoryMenu { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
