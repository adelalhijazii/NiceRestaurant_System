namespace NiceRestaurant.Models.Repository
{
    public class MasterCountingRepository : IRepository<MasterCounting>
    {
        public MasterCountingRepository(AppDbContext _db)
        {
            Db = _db;
        }

        public AppDbContext Db { get; }

        public void Active(int id, MasterCounting entity)
        {
            MasterCounting data = Find(id);
            data.IsActive = !data.IsActive;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public void Add(MasterCounting entity)
        {
            entity.IsActive = true;
            Db.MasterCounting.Add(entity);
            Db.SaveChanges();
        }

        public void Delete(int id, MasterCounting entity)
        {
            MasterCounting data = Find(id);
            data.IsActive = false;
            data.IsDelete = true;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public MasterCounting Find(int id)
        {
            var data = Db.MasterCounting.SingleOrDefault(x => x.MasterCountingId == id);
            return data;
        }

        public void Update(int id, MasterCounting entity)
        {
            Db.MasterCounting.Update(entity);
            Db.SaveChanges();
        }

        public IList<MasterCounting> View()
        {
            return Db.MasterCounting.Where(data => data.IsDelete == false).ToList();
        }

        public IList<MasterCounting> ViewFromClient()
        {
            return Db.MasterCounting.Where(data => data.IsDelete == false && data.IsActive == true).ToList();
        }
    }
}
