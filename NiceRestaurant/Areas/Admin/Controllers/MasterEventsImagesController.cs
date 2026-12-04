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
    public class MasterEventsImagesController : Controller
    {
        public IRepository<MasterEventsImages> MasterEventsImages { get; }

        public UserManager<AppUser> UserManager { get; }

        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Hosting { get; }

        public MasterEventsImagesController(IRepository<MasterEventsImages> _masterEventsImages, UserManager<AppUser> _userManager, Microsoft.AspNetCore.Hosting.IHostingEnvironment _hosting)
        {
            MasterEventsImages = _masterEventsImages;
            UserManager = _userManager;
            Hosting = _hosting;
        }

        public ActionResult Index()
        {
            var data = MasterEventsImages.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterEventsImages.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterEventsImages.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterEventsImagesViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                if (!ModelState.IsValid)
                {
                    return View();
                }
                string ImageName = "";
                if (collection.MasterEventsImagesFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterEventsImages");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterEventsImagesFile.FileName);
                    ImageName = "MasterEventsImagesImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterEventsImagesFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                MasterEventsImages obj = new MasterEventsImages
                {
                    MasterEventsImagesId = collection.MasterEventsImagesId,
                    MasterEventsImagesImageUrl = ImageName,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterEventsImages.Add(obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterEventsImages.Find(id);
            MasterEventsImagesViewModel eventsimagesmodel = new MasterEventsImagesViewModel();
            eventsimagesmodel.MasterEventsImagesId = data.MasterEventsImagesId;
            eventsimagesmodel.MasterEventsImagesImageUrl = data.MasterEventsImagesImageUrl;
            eventsimagesmodel.CreateUser = data.CreateUser;
            eventsimagesmodel.CreateDate = data.CreateDate;
            return View(eventsimagesmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterEventsImagesViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                string ImageName = "";
                if (collection.MasterEventsImagesFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterEventsImages");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterEventsImagesFile.FileName);
                    ImageName = "MasterEventsImagesImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterEventsImagesFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                var obj = new MasterEventsImages
                {
                    MasterEventsImagesId = collection.MasterEventsImagesId,
                    MasterEventsImagesImageUrl = (ImageName != "") ? ImageName : collection.MasterEventsImagesImageUrl,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterEventsImages.Update(id, obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterEventsImages.Delete(Delete, new Models.MasterEventsImages { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
