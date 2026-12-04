namespace NiceRestaurant.Models.Repository
{
    public class MasterFindUsRepository : IRepository<MasterFindUs>
    {
        public MasterFindUsRepository(AppDbContext _db)
        {
            Db = _db;
        }

        public AppDbContext Db { get; }

        public void Active(int id, MasterFindUs entity)
        {
            MasterFindUs data = Find(id);
            data.IsActive = !data.IsActive;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public void Add(MasterFindUs entity)
        {
            entity.IsActive = true;
            Db.MasterFindUs.Add(entity);
            Db.SaveChanges();
        }

        public void Delete(int id, MasterFindUs entity)
        {
            MasterFindUs data = Find(id);
            data.IsActive = false;
            data.IsDelete = true;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public MasterFindUs Find(int id)
        {
            var data = Db.MasterFindUs.SingleOrDefault(x => x.MasterFindUsId == id);
            return data;
        }

        public void Update(int id, MasterFindUs entity)
        {
            Db.MasterFindUs.Update(entity);
            Db.SaveChanges();
        }

        public IList<MasterFindUs> View()
        {
            return Db.MasterFindUs.Where(data => data.IsDelete == false).ToList();
        }

        public IList<MasterFindUs> ViewFromClient()
        {
            return Db.MasterFindUs.Where(data => data.IsDelete == false && data.IsActive == true).ToList();
        }
    }
}
