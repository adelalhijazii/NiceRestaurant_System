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
    public class MasterBookTableController : Controller
    {
        public IRepository<MasterBookTable> MasterBookTable { get; }

        public UserManager<AppUser> UserManager { get; }

        public Microsoft.AspNetCore.Hosting.IHostingEnvironment Hosting { get; }

        public MasterBookTableController(IRepository<MasterBookTable> _masterBookTable, UserManager<AppUser> _userManager, Microsoft.AspNetCore.Hosting.IHostingEnvironment _hosting)
        {
            MasterBookTable = _masterBookTable;
            UserManager = _userManager;
            Hosting = _hosting;
        }

        public ActionResult Index()
        {
            var data = MasterBookTable.View();
            return View(data);
        }

        public ActionResult Active(int id)
        {
            var data = MasterBookTable.Find(id);
            data.EditDate = DateTime.Now;
            data.EditUser = User.Identity.Name;
            MasterBookTable.Active(id, data);
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MasterBookTableViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                if (!ModelState.IsValid)
                {
                    return View();
                }
                string ImageName = "";
                if (collection.MasterBookTableFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterBookTable");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterBookTableFile.FileName);
                    ImageName = "MasterBookTableImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterBookTableFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                MasterBookTable obj = new MasterBookTable
                {
                    MasterBookTableId = collection.MasterBookTableId,
                    MasterBookTableOpeningHoursIcon = collection.MasterBookTableOpeningHoursIcon,
                    MasterBookTableOpeningHoursDescription = collection.MasterBookTableOpeningHoursDescription,
                    MasterBookTableLocationIcon = collection.MasterBookTableLocationIcon,
                    MasterBookTableLocationDescription = collection.MasterBookTableLocationDescription,
                    MasterBookTableCallUsIcon = collection.MasterBookTableCallUsIcon,
                    MasterBookTableCallUsDescription = collection.MasterBookTableCallUsDescription,
                    MasterBookTableImageUrl = ImageName,
                    CreateUser = user.Id,
                    CreateDate = DateTime.Now,
                    IsActive = true
                };
                MasterBookTable.Add(obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            var data = MasterBookTable.Find(id);
            MasterBookTableViewModel booktablemodel = new MasterBookTableViewModel();
            booktablemodel.MasterBookTableId = data.MasterBookTableId;
            booktablemodel.MasterBookTableOpeningHoursIcon = data.MasterBookTableOpeningHoursIcon;
            booktablemodel.MasterBookTableOpeningHoursDescription = data.MasterBookTableOpeningHoursDescription;
            booktablemodel.MasterBookTableLocationIcon = data.MasterBookTableLocationIcon;
            booktablemodel.MasterBookTableLocationDescription = data.MasterBookTableLocationDescription;
            booktablemodel.MasterBookTableCallUsIcon = data.MasterBookTableCallUsIcon;
            booktablemodel.MasterBookTableCallUsDescription = data.MasterBookTableCallUsDescription;
            booktablemodel.MasterBookTableImageUrl = data.MasterBookTableImageUrl;
            booktablemodel.CreateUser = data.CreateUser;
            booktablemodel.CreateDate = data.CreateDate;
            return View(booktablemodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MasterBookTableViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                string ImageName = "";
                if (collection.MasterBookTableFile != null)
                {
                    string PathImage = Path.Combine(Hosting.WebRootPath, "Pictures/MasterBookTable");
                    if (!Directory.Exists(PathImage))
                    {
                        Directory.CreateDirectory(PathImage);
                    }
                    FileInfo fi = new FileInfo(collection.MasterBookTableFile.FileName);
                    ImageName = "MasterBookTableImageUrl" + Guid.NewGuid() + fi.Extension;

                    string FullPath = Path.Combine(PathImage, ImageName);
                    collection.MasterBookTableFile.CopyTo(new FileStream(FullPath, FileMode.Create));
                }
                var obj = new MasterBookTable
                {
                    MasterBookTableId = collection.MasterBookTableId,
                    MasterBookTableOpeningHoursIcon = collection.MasterBookTableOpeningHoursIcon,
                    MasterBookTableOpeningHoursDescription = collection.MasterBookTableOpeningHoursDescription,
                    MasterBookTableLocationIcon = collection.MasterBookTableLocationIcon,
                    MasterBookTableLocationDescription = collection.MasterBookTableLocationDescription,
                    MasterBookTableCallUsIcon = collection.MasterBookTableCallUsIcon,
                    MasterBookTableCallUsDescription = collection.MasterBookTableCallUsDescription,
                    MasterBookTableImageUrl = (ImageName != "") ? ImageName : collection.MasterBookTableImageUrl,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now,
                    IsActive = true
                };
                MasterBookTable.Update(id, obj);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            MasterBookTable.Delete(Delete, new Models.MasterBookTable { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
