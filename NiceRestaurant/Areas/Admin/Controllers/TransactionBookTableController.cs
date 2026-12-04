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
    public class TransactionBookTableController : Controller
    {
        public IRepository<TransactionBookTable> TransactionBookTable { get; }
        public UserManager<AppUser> UserManager { get; }

        public TransactionBookTableController(IRepository<TransactionBookTable> _transactionBookTable, UserManager<AppUser> _userManager)
        {
            TransactionBookTable = _transactionBookTable;
            UserManager = _userManager;
        }

        public ActionResult Index()
        {
            var data = TransactionBookTable.View();
            return View(data);
        }

        public ActionResult Edit(int id)
        {
            var data = TransactionBookTable.Find(id);
            TransactionBookTableViewModel booktablemodel = new TransactionBookTableViewModel();
            booktablemodel.TransactionBookTableId = data.TransactionBookTableId;
            booktablemodel.TransactionBookTableName = data.TransactionBookTableName;
            booktablemodel.TransactionBookTableEmail = data.TransactionBookTableEmail;
            booktablemodel.TransactionBookTableMobileNumber = data.TransactionBookTableMobileNumber;
            booktablemodel.TransactionBookTableNumberOfGuests = data.TransactionBookTableNumberOfGuests;
            booktablemodel.TransactionBookTableDate = data.TransactionBookTableDate;
            booktablemodel.TransactionBookTableTime = data.TransactionBookTableTime;
            booktablemodel.TransactionBookTableSpecialRequests = data.TransactionBookTableSpecialRequests;
            booktablemodel.CreateUser = data.CreateUser;
            booktablemodel.CreateDate = data.CreateDate;
            return View(booktablemodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, TransactionBookTableViewModel collection)
        {
            try
            {
                var user = await UserManager.FindByNameAsync(User.Identity.Name);
                var data = new TransactionBookTable
                {
                    TransactionBookTableId = collection.TransactionBookTableId,
                    TransactionBookTableName = collection.TransactionBookTableName,
                    TransactionBookTableEmail = collection.TransactionBookTableEmail,
                    TransactionBookTableMobileNumber = collection.TransactionBookTableMobileNumber,
                    TransactionBookTableNumberOfGuests = collection.TransactionBookTableNumberOfGuests,
                    TransactionBookTableDate = collection.TransactionBookTableDate,
                    TransactionBookTableTime = collection.TransactionBookTableTime,
                    TransactionBookTableSpecialRequests = collection.TransactionBookTableSpecialRequests,
                    CreateUser = collection.CreateUser,
                    CreateDate = collection.CreateDate,
                    EditUser = user.Id,
                    EditDate = DateTime.Now
                };
                TransactionBookTable.Update(id, data);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int Delete)
        {
            TransactionBookTable.Delete(Delete, new TransactionBookTable { EditUser = User.Identity.Name, EditDate = DateTime.Now });
            return RedirectToAction(nameof(Index));
        }
    }
}
