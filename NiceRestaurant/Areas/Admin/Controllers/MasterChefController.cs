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
    public class MasterChefController : Controller
    {
        public IRepository<MasterChef> MasterChef { get; }

        public UserManager<AppUser> UserManager { get; }

        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Hosting { get; }

        public MasterChefController(IRepository<MasterChef> _masterChef, UserManager<AppUser> _userManager, Microsoft.AspNetCore.Hosting.IHostingEnvironment _hosting)
        {
            MasterChef = _masterChef;
            UserManager = _userManager;
            Hosting = _hosting;
        }

        public ActionResult Index()
        {
            var data = MasterChef.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterChef.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterChef.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterChefViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                if (!ModelState.IsValid)
                {
                    return View();
                }
                string ImageName = "";
                if (collection.MasterChefFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterChef");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterChefFile.FileName);
                    ImageName = "MasterChefImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterChefFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                MasterChef obj = new MasterChef
                {
                    MasterChefId = collection.MasterChefId,
                    MasterChefTitle = collection.MasterChefTitle,
                    MasterChefBreef = collection.MasterChefBreef,
                    MasterChefDescription = collection.MasterChefDescription,
                    MasterChefImageUrl = ImageName,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterChef.Add(obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterChef.Find(id);
            MasterChefViewModel chefmodel = new MasterChefViewModel();
            chefmodel.MasterChefId = data.MasterChefId;
            chefmodel.MasterChefTitle = data.MasterChefTitle;
            chefmodel.MasterChefBreef = data.MasterChefBreef;
            chefmodel.MasterChefDescription = data.MasterChefDescription;
            chefmodel.MasterChefImageUrl = data.MasterChefImageUrl;
            chefmodel.CreateUser = data.CreateUser;
            chefmodel.CreateDate = data.CreateDate;
            return View(chefmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterChefViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                string ImageName = "";
                if (collection.MasterChefFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterChef");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterChefFile.FileName);
                    ImageName = "MasterChefImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterChefFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                var obj = new MasterChef
                {
                    MasterChefId = collection.MasterChefId,
                    MasterChefTitle = collection.MasterChefTitle,
                    MasterChefBreef = collection.MasterChefBreef,
                    MasterChefDescription = collection.MasterChefDescription,
                    MasterChefImageUrl = (ImageName != "") ? ImageName : collection.MasterChefImageUrl,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterChef.Update(id, obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterChef.Delete(Delete, new Models.MasterChef { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
