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
    public class MasterCountingController : Controller
    {
        public IRepository<MasterCounting> MasterCounting { get; }

        public UserManager<AppUser> UserManager { get; }

        public MasterCountingController(IRepository<MasterCounting> _masterCounting, UserManager<AppUser> _userManager)
        {
            MasterCounting = _masterCounting;
            UserManager = _userManager;
        }

        public ActionResult Index()
        {
            var data = MasterCounting.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterCounting.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterCounting.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterCountingViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterCounting
                {
                    MasterCountingId = collection.MasterCountingId,
                    MasterCountingYearsExperience = collection.MasterCountingYearsExperience,
                    MasterCountingExpertChefs = collection.MasterCountingExpertChefs,
                    MasterCountingCulinaryAwards = collection.MasterCountingCulinaryAwards,
                    MasterCountingHappyCustomers = collection.MasterCountingHappyCustomers,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterCounting.Add(data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterCounting.Find(id);
            MasterCountingViewModel countingmodel = new MasterCountingViewModel();
            countingmodel.MasterCountingId = data.MasterCountingId;
            countingmodel.MasterCountingYearsExperience = data.MasterCountingYearsExperience;
            countingmodel.MasterCountingExpertChefs = data.MasterCountingExpertChefs;
            countingmodel.MasterCountingCulinaryAwards = data.MasterCountingCulinaryAwards;
            countingmodel.MasterCountingHappyCustomers = data.MasterCountingHappyCustomers;
            countingmodel.CreateUser = data.CreateUser;
            countingmodel.CreateDate = data.CreateDate;
            return View(countingmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterCountingViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new MasterCounting
                {
                    MasterCountingId = collection.MasterCountingId,
                    MasterCountingYearsExperience = collection.MasterCountingYearsExperience,
                    MasterCountingExpertChefs = collection.MasterCountingExpertChefs,
                    MasterCountingCulinaryAwards = collection.MasterCountingCulinaryAwards,
                    MasterCountingHappyCustomers = collection.MasterCountingHappyCustomers,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterCounting.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterCounting.Delete(Delete, new Models.MasterCounting { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
