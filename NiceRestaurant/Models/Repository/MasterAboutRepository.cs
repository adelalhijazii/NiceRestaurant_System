namespace NiceRestaurant.Models.Repository
{
    public class MasterAboutRepository : IRepository<MasterAbout>
    {
        public MasterAboutRepository(AppDbContext _db)
        {
            Db = _db;
        }

        public AppDbContext Db { get; }

        public void Active(int id, MasterAbout entity)
        {
            MasterAbout data = Find(id);
            data.IsActive = !data.IsActive;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public void Add(MasterAbout entity)
        {
            entity.IsActive = true;
            Db.MasterAbout.Add(entity);
            Db.SaveChanges();
        }

        public void Delete(int id, MasterAbout entity)
        {
            MasterAbout data = Find(id);
            data.IsActive = false;
            data.IsDelete = true;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public MasterAbout Find(int id)
        {
            var data = Db.MasterAbout.SingleOrDefault(x => x.MasterAboutId == id);
            return data;
        }

        public void Update(int id, MasterAbout entity)
        {
            Db.MasterAbout.Update(entity);
            Db.SaveChanges();
        }

        public IList<MasterAbout> View()
        {
            return Db.MasterAbout.Where(data => data.IsDelete == false).ToList();
        }

        public IList<MasterAbout> ViewFromClient()
        {
            return Db.MasterAbout.Where(data => data.IsDelete == false && data.IsActive == true).ToList();
        }
    }
}
