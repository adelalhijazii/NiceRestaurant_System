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
    public class MasterFindUsController : Controller
    {
        public IRepository<MasterFindUs> MasterFindUs { get; }

        public UserManager<AppUser> UserManager { get; }

        public MasterFindUsController(IRepository<MasterFindUs> _masterFindUs, UserManager<AppUser> _userManager)
        {
            MasterFindUs = _masterFindUs;
            UserManager = _userManager;
        }

        public ActionResult Index()
        {
            var data = MasterFindUs.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterFindUs.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterFindUs.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterFindUsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterFindUs
                {
                    MasterFindUsId = collection.MasterFindUsId,
                    MasterFindUsOurLocationIcon = collection.MasterFindUsOurLocationIcon,
                    MasterFindUsOurLocationDescription = collection.MasterFindUsOurLocationDescription,
                    MasterFindUsReservationsIcon = collection.MasterFindUsReservationsIcon,
                    MasterFindUsReservationsDescription = collection.MasterFindUsReservationsDescription,
                    MasterFindUsHoursIcon = collection.MasterFindUsHoursIcon,
                    MasterFindUsHoursDescription = collection.MasterFindUsHoursDescription,
                    MasterFindUsMakeReservationUrl = collection.MasterFindUsMakeReservationUrl,
                    MasterFindUsContactUsUrl = collection.MasterFindUsContactUsUrl,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterFindUs.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterFindUs.Find(id);
            MasterFindUsViewModel findusmodel = new MasterFindUsViewModel();
            findusmodel.MasterFindUsId = data.MasterFindUsId;
            findusmodel.MasterFindUsOurLocationIcon = data.MasterFindUsOurLocationIcon;
            findusmodel.MasterFindUsOurLocationDescription = data.MasterFindUsOurLocationDescription;
            findusmodel.MasterFindUsReservationsIcon = data.MasterFindUsReservationsIcon;
            findusmodel.MasterFindUsReservationsDescription = data.MasterFindUsReservationsDescription;
            findusmodel.MasterFindUsHoursIcon = data.MasterFindUsHoursIcon;
            findusmodel.MasterFindUsHoursDescription = data.MasterFindUsHoursDescription;
            findusmodel.MasterFindUsMakeReservationUrl = data.MasterFindUsMakeReservationUrl;
            findusmodel.MasterFindUsContactUsUrl = data.MasterFindUsContactUsUrl;
            findusmodel.CreateUser = data.CreateUser;
            findusmodel.CreateDate = data.CreateDate;
            return View(findusmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterFindUsViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterFindUs
                {
                    MasterFindUsId = collection.MasterFindUsId,
                    MasterFindUsOurLocationIcon = collection.MasterFindUsOurLocationIcon,
                    MasterFindUsOurLocationDescription = collection.MasterFindUsOurLocationDescription,
                    MasterFindUsReservationsIcon = collection.MasterFindUsReservationsIcon,
                    MasterFindUsReservationsDescription = collection.MasterFindUsReservationsDescription,
                    MasterFindUsHoursIcon = collection.MasterFindUsHoursIcon,
                    MasterFindUsHoursDescription = collection.MasterFindUsHoursDescription,
                    MasterFindUsMakeReservationUrl = collection.MasterFindUsMakeReservationUrl,
                    MasterFindUsContactUsUrl = collection.MasterFindUsContactUsUrl,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterFindUs.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterFindUs.Delete(Delete, new Models.MasterFindUs { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
