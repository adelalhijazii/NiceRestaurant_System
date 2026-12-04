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
    public class MasterItemMenuController : Controller
    {
        public IRepository<MasterItemMenu> MasterItemMenu { get; }

        public IRepository<MasterCategoryMenu> MasterCategoryMenu { get; }

        public UserManager<AppUser> UserManager { get; }

        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Hosting { get; }

        public MasterItemMenuController(IRepository<MasterItemMenu> _masterItemMenu, IRepository<MasterCategoryMenu> _masterCategoryMenu, UserManager<AppUser> _userManager, Microsoft.AspNetCore.Hosting.IHostingEnvironment _hosting)
        {
            MasterItemMenu = _masterItemMenu;
            MasterCategoryMenu = _masterCategoryMenu;
            UserManager = _userManager;
            Hosting = _hosting;
        }

        public ActionResult Index()
        {
            var data = MasterItemMenu.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterItemMenu.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterItemMenu.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            var data = MasterCategoryMenu.View();
            ViewBag.category = data;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterItemMenuViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                if (!ModelState.IsValid)
                {
                    return View();
                }
                string ImageName = "";
                if (collection.MasterItemMenuFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterItemMenu");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterItemMenuFile.FileName);
                    ImageName = "MasterItemMenuImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterItemMenuFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                MasterItemMenu obj = new MasterItemMenu
                {
                    MasterItemMenuId = collection.MasterItemMenuId,
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterItemMenuTitle = collection.MasterItemMenuTitle,
                    MasterItemMenuBreef = collection.MasterItemMenuBreef,
                    MasterItemMenuDescription = collection.MasterItemMenuDescription,
                    MasterItemMenuPrice = collection.MasterItemMenuPrice,
                    MasterItemMenuImageUrl = ImageName,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterItemMenu.Add(obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterItemMenu.Find(id);
            var data2 = MasterCategoryMenu.View();
            ViewBag.category = data2;
            MasterItemMenuViewModel itemmenumodel = new MasterItemMenuViewModel();
            itemmenumodel.MasterItemMenuId = data.MasterItemMenuId;
            itemmenumodel.MasterCategoryMenuId = data.MasterCategoryMenuId;
            itemmenumodel.MasterItemMenuTitle = data.MasterItemMenuTitle;
            itemmenumodel.MasterItemMenuBreef = data.MasterItemMenuBreef;
            itemmenumodel.MasterItemMenuDescription = data.MasterItemMenuDescription;
            itemmenumodel.MasterItemMenuPrice = data.MasterItemMenuPrice;
            itemmenumodel.MasterItemMenuImageUrl = data.MasterItemMenuImageUrl;
            itemmenumodel.CreateUser = data.CreateUser;
            itemmenumodel.CreateDate = data.CreateDate;
            return View(itemmenumodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterItemMenuViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                string ImageName = "";
                if (collection.MasterItemMenuFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterItemMenu");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterItemMenuFile.FileName);
                    ImageName = "MasterItemMenuImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterItemMenuFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                var obj = new MasterItemMenu
                {
                    MasterItemMenuId = collection.MasterItemMenuId,
                    MasterCategoryMenuId = collection.MasterCategoryMenuId,
                    MasterItemMenuTitle = collection.MasterItemMenuTitle,
                    MasterItemMenuBreef = collection.MasterItemMenuBreef,
                    MasterItemMenuDescription = collection.MasterItemMenuDescription,
                    MasterItemMenuPrice = collection.MasterItemMenuPrice,
                    MasterItemMenuImageUrl = (ImageName != "") ? ImageName : collection.MasterItemMenuImageUrl,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterItemMenu.Update(id, obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterItemMenu.Delete(Delete, new Models.MasterItemMenu { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
