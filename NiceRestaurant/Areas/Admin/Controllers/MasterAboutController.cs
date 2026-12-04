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
    public class MasterAboutController : Controller
    {
        public IRepository<MasterAbout> MasterAbout { get; }

        public UserManager<AppUser> UserManager { get; }

        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Hosting { get; }

        public MasterAboutController(IRepository<MasterAbout> _masterAbout, UserManager<AppUser> _userManager, Microsoft.AspNetCore.Hosting.IHostingEnvironment _hosting)
        {
            MasterAbout = _masterAbout;
            UserManager = _userManager;
            Hosting = _hosting;
        }

        public ActionResult Index()
        {
            var data = MasterAbout.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterAbout.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterAbout.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterAboutViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                if (!ModelState.IsValid)
                {
                    return View();
                }
                string AboutChefImageName = "";
                string AboutImageName1 = "";
                string AboutImageName2 = "";
                if (collection.MasterAboutChefFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterAbout");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterAboutChefFile.FileName);
                    AboutChefImageName = "MasterAboutChefImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, AboutChefImageName);
                    collection.MasterAboutChefFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                if (collection.MasterAboutFile1 != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterAbout");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterAboutFile1.FileName);
                    AboutImageName1 = "MasterAboutImageUrl1" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, AboutImageName1);
                    collection.MasterAboutFile1.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                if (collection.MasterAboutFile2 != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterAbout");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterAboutFile2.FileName);
                    AboutImageName2 = "MasterAboutImageUrl2" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, AboutImageName2);
                    collection.MasterAboutFile2.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                MasterAbout obj = new MasterAbout
                {
                    MasterAboutId = collection.MasterAboutId,
                    MasterAboutTitle = collection.MasterAboutTitle,
                    MasterAboutBreef = collection.MasterAboutBreef,
                    MasterAboutDescription = collection.MasterAboutDescription,
                    MasterAboutChefImageUrl = AboutChefImageName,
                    MasterAboutChefTitle = collection.MasterAboutChefTitle,
                    MasterAboutChefBreef = collection.MasterAboutChefBreef,
                    MasterAboutDate = collection.MasterAboutDate,
                    MasterAboutImageUrl1 = AboutImageName1,
                    MasterAboutImageUrl2 = AboutImageName2,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterAbout.Add(obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterAbout.Find(id);
            MasterAboutViewModel aboutmodel = new MasterAboutViewModel();
            aboutmodel.MasterAboutId = data.MasterAboutId;
            aboutmodel.MasterAboutTitle = data.MasterAboutTitle;
            aboutmodel.MasterAboutBreef = data.MasterAboutBreef;
            aboutmodel.MasterAboutDescription = data.MasterAboutDescription;
            aboutmodel.MasterAboutChefImageUrl = data.MasterAboutChefImageUrl;
            aboutmodel.MasterAboutChefTitle = data.MasterAboutChefTitle;
            aboutmodel.MasterAboutChefBreef = data.MasterAboutChefBreef;
            aboutmodel.MasterAboutDate = data.MasterAboutDate;
            aboutmodel.MasterAboutImageUrl1 = data.MasterAboutImageUrl1;
            aboutmodel.MasterAboutImageUrl2 = data.MasterAboutImageUrl2;
            aboutmodel.CreateUser = data.CreateUser;
            aboutmodel.CreateDate = data.CreateDate;
            return View(aboutmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterAboutViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                string AboutChefImageName = "";
                string AboutImageName1 = "";
                string AboutImageName2 = "";
                if (collection.MasterAboutChefFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterAbout");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterAboutChefFile.FileName);
                    AboutChefImageName = "MasterAboutChefImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, AboutChefImageName);
                    collection.MasterAboutChefFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                if (collection.MasterAboutFile1 != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterAbout");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterAboutFile1.FileName);
                    AboutImageName1 = "MasterAboutImageUrl1" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, AboutImageName1);
                    collection.MasterAboutFile1.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                if (collection.MasterAboutFile2 != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterAbout");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterAboutFile2.FileName);
                    AboutImageName2 = "MasterAboutImageUrl2" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, AboutImageName2);
                    collection.MasterAboutFile2.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                var obj = new MasterAbout
                {
                    MasterAboutId = collection.MasterAboutId,
                    MasterAboutTitle = collection.MasterAboutTitle,
                    MasterAboutBreef = collection.MasterAboutBreef,
                    MasterAboutDescription = collection.MasterAboutDescription,
                    MasterAboutChefImageUrl = (AboutChefImageName != "") ? AboutChefImageName : collection.MasterAboutChefImageUrl,
                    MasterAboutChefTitle = collection.MasterAboutChefTitle,
                    MasterAboutChefBreef = collection.MasterAboutChefBreef,
                    MasterAboutDate = collection.MasterAboutDate,
                    MasterAboutImageUrl1 = (AboutImageName1 != "") ? AboutImageName1 : collection.MasterAboutImageUrl1,
                    MasterAboutImageUrl2 = (AboutImageName2 != "") ? AboutImageName2 : collection.MasterAboutImageUrl2,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterAbout.Update(id, obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterAbout.Delete(Delete, new Models.MasterAbout { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
