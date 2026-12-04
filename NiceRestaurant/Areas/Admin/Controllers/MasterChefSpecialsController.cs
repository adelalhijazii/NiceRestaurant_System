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
    public class MasterChefSpecialsController : Controller
    {
        public IRepository<MasterChefSpecials> MasterChefSpecials { get; }

        public UserManager<AppUser> UserManager { get; }

        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Hosting { get; }

        public MasterChefSpecialsController(IRepository<MasterChefSpecials> _masterChefSpecials, UserManager<AppUser> _userManager, Microsoft.AspNetCore.Hosting.IHostingEnvironment _hosting)
        {
            MasterChefSpecials = _masterChefSpecials;
            UserManager = _userManager;
            Hosting = _hosting;
        }

        public ActionResult Index()
        {
            var data = MasterChefSpecials.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterChefSpecials.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterChefSpecials.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterChefSpecialsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                if (!ModelState.IsValid)
                {
                    return View();
                }
                string ImageName = "";
                if (collection.MasterChefSpecialsFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterChefSpecials");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterChefSpecialsFile.FileName);
                    ImageName = "MasterChefSpecialsImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterChefSpecialsFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                MasterChefSpecials obj = new MasterChefSpecials
                {
                    MasterChefSpecialsId = collection.MasterChefSpecialsId,
                    MasterChefSpecialsTitle = collection.MasterChefSpecialsTitle,
                    MasterChefSpecialsBreef = collection.MasterChefSpecialsBreef,
                    MasterChefSpecialsPrice = collection.MasterChefSpecialsPrice,
                    MasterChefSpecialsNote = collection.MasterChefSpecialsNote,
                    MasterChefSpecialsImageUrl = ImageName,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterChefSpecials.Add(obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterChefSpecials.Find(id);
            MasterChefSpecialsViewModel chefspecialsmodel = new MasterChefSpecialsViewModel();
            chefspecialsmodel.MasterChefSpecialsId = data.MasterChefSpecialsId;
            chefspecialsmodel.MasterChefSpecialsTitle = data.MasterChefSpecialsTitle;
            chefspecialsmodel.MasterChefSpecialsBreef = data.MasterChefSpecialsBreef;
            chefspecialsmodel.MasterChefSpecialsPrice = data.MasterChefSpecialsPrice;
            chefspecialsmodel.MasterChefSpecialsNote = data.MasterChefSpecialsNote;
            chefspecialsmodel.MasterChefSpecialsImageUrl = data.MasterChefSpecialsImageUrl;
            chefspecialsmodel.CreateUser = data.CreateUser;
            chefspecialsmodel.CreateDate = data.CreateDate;
            return View(chefspecialsmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterChefSpecialsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                string ImageName = "";
                if (collection.MasterChefSpecialsFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterChefSpecials");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterChefSpecialsFile.FileName);
                    ImageName = "MasterChefSpecialsImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterChefSpecialsFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                var obj = new MasterChefSpecials
                {
                    MasterChefSpecialsId = collection.MasterChefSpecialsId,
                    MasterChefSpecialsTitle = collection.MasterChefSpecialsTitle,
                    MasterChefSpecialsBreef = collection.MasterChefSpecialsBreef,
                    MasterChefSpecialsPrice = collection.MasterChefSpecialsPrice,
                    MasterChefSpecialsNote = collection.MasterChefSpecialsNote,
                    MasterChefSpecialsImageUrl = (ImageName != "") ? ImageName : collection.MasterChefSpecialsImageUrl,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterChefSpecials.Update(id, obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterChefSpecials.Delete(Delete, new Models.MasterChefSpecials { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
