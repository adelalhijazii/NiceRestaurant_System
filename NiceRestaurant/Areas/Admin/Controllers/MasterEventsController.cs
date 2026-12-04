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
    public class MasterEventsController : Controller
    {
        public IRepository<MasterEvents> MasterEvents { get; }

        public UserManager<AppUser> UserManager { get; }

        public MasterEventsController(IRepository<MasterEvents> _masterEvents, UserManager<AppUser> _userManager)
        {
            MasterEvents = _masterEvents;
            UserManager = _userManager;
        }

        public ActionResult Index()
        {
            var data = MasterEvents.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterEvents.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterEvents.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterEventsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterEvents
                {
                    MasterEventsId = collection.MasterEventsId,
                    MasterEventsIcon = collection.MasterEventsIcon,
                    MasterEventsTitle = collection.MasterEventsTitle,
                    MasterEventsBreef = collection.MasterEventsBreef,
                    MasterEventsDescription = collection.MasterEventsDescription,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterEvents.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterEvents.Find(id);
            MasterEventsViewModel eventsmodel = new MasterEventsViewModel();
            eventsmodel.MasterEventsId = data.MasterEventsId;
            eventsmodel.MasterEventsIcon = data.MasterEventsIcon;
            eventsmodel.MasterEventsTitle = data.MasterEventsTitle;
            eventsmodel.MasterEventsBreef = data.MasterEventsBreef;
            eventsmodel.MasterEventsDescription = data.MasterEventsDescription;
            eventsmodel.CreateUser = data.CreateUser;
            eventsmodel.CreateDate = data.CreateDate;
            return View(eventsmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterEventsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterEvents
                {
                    MasterEventsId = collection.MasterEventsId,
                    MasterEventsIcon = collection.MasterEventsIcon,
                    MasterEventsTitle = collection.MasterEventsTitle,
                    MasterEventsBreef = collection.MasterEventsBreef,
                    MasterEventsDescription = collection.MasterEventsDescription,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterEvents.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterEvents.Delete(Delete, new Models.MasterEvents { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
