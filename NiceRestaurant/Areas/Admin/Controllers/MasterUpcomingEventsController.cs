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
    public class MasterUpcomingEventsController : Controller
    {
        public IRepository<MasterUpcomingEvents> MasterUpcomingEvents { get; }

        public UserManager<AppUser> UserManager { get; }

        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Hosting { get; }

        public MasterUpcomingEventsController(IRepository<MasterUpcomingEvents> _masterUpcomingEvents, UserManager<AppUser> _userManager, Microsoft.AspNetCore.Hosting.IHostingEnvironment _hosting)
        {
            MasterUpcomingEvents = _masterUpcomingEvents;
            UserManager = _userManager;
            Hosting = _hosting;
        }

        public ActionResult Index()
        {
            var data = MasterUpcomingEvents.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterUpcomingEvents.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterUpcomingEvents.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterUpcomingEventsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                if (!ModelState.IsValid)
                {
                    return View();
                }
                string ImageName = "";
                if (collection.MasterUpcomingEventsFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterUpcomingEvents");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterUpcomingEventsFile.FileName);
                    ImageName = "MasterUpcomingEventsImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterUpcomingEventsFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                MasterUpcomingEvents obj = new MasterUpcomingEvents
                {
                    MasterUpcomingEventsId = collection.MasterUpcomingEventsId,
                    MasterUpcomingEventsTitle = collection.MasterUpcomingEventsTitle,
                    MasterUpcomingEventsBreef = collection.MasterUpcomingEventsBreef,
                    MasterUpcomingEventsDescription = collection.MasterUpcomingEventsDescription,
                    MasterUpcomingEventsUrl = collection.MasterUpcomingEventsUrl,
                    MasterUpcomingEventsDate = collection.MasterUpcomingEventsDate,
                    MasterUpcomingEventsImageUrl = ImageName,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterUpcomingEvents.Add(obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterUpcomingEvents.Find(id);
            MasterUpcomingEventsViewModel upcomingeventsmodel = new MasterUpcomingEventsViewModel();
            upcomingeventsmodel.MasterUpcomingEventsId = data.MasterUpcomingEventsId;
            upcomingeventsmodel.MasterUpcomingEventsTitle = data.MasterUpcomingEventsTitle;
            upcomingeventsmodel.MasterUpcomingEventsBreef = data.MasterUpcomingEventsBreef;
            upcomingeventsmodel.MasterUpcomingEventsDescription = data.MasterUpcomingEventsDescription;
            upcomingeventsmodel.MasterUpcomingEventsUrl = data.MasterUpcomingEventsUrl;
            upcomingeventsmodel.MasterUpcomingEventsDate = data.MasterUpcomingEventsDate;
            upcomingeventsmodel.MasterUpcomingEventsImageUrl = data.MasterUpcomingEventsImageUrl;
            upcomingeventsmodel.CreateUser = data.CreateUser;
            upcomingeventsmodel.CreateDate = data.CreateDate;
            return View(upcomingeventsmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterUpcomingEventsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                string ImageName = "";
                if (collection.MasterUpcomingEventsFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterUpcomingEvents");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterUpcomingEventsFile.FileName);
                    ImageName = "MasterUpcomingEventsImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterUpcomingEventsFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                var obj = new MasterUpcomingEvents
                {
                    MasterUpcomingEventsId = collection.MasterUpcomingEventsId,
                    MasterUpcomingEventsTitle = collection.MasterUpcomingEventsTitle,
                    MasterUpcomingEventsBreef = collection.MasterUpcomingEventsBreef,
                    MasterUpcomingEventsDescription = collection.MasterUpcomingEventsDescription,
                    MasterUpcomingEventsUrl = collection.MasterUpcomingEventsUrl,
                    MasterUpcomingEventsDate = collection.MasterUpcomingEventsDate,
                    MasterUpcomingEventsImageUrl = (ImageName != "") ? ImageName : collection.MasterUpcomingEventsImageUrl,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterUpcomingEvents.Update(id, obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterUpcomingEvents.Delete(Delete, new Models.MasterUpcomingEvents { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
