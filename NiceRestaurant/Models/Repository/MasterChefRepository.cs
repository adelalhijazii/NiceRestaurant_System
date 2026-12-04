namespace NiceRestaurant.Models.Repository
{
    public class MasterChefRepository : IRepository<MasterChef>
    {
        public MasterChefRepository(AppDbContext _db)
        {
            Db = _db;
        }

        public AppDbContext Db { get; }

        public void Active(int id, MasterChef entity)
        {
            MasterChef data = Find(id);
            data.IsActive = !data.IsActive;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public void Add(MasterChef entity)
        {
            entity.IsActive = true;
            Db.MasterChef.Add(entity);
            Db.SaveChanges();
        }

        public void Delete(int id, MasterChef entity)
        {
            MasterChef data = Find(id);
            data.IsActive = false;
            data.IsDelete = true;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public MasterChef Find(int id)
        {
            var data = Db.MasterChef.SingleOrDefault(x => x.MasterChefId == id);
            return data;
        }

        public void Update(int id, MasterChef entity)
        {
            Db.MasterChef.Update(entity);
            Db.SaveChanges();
        }

        public IList<MasterChef> View()
        {
            return Db.MasterChef.Where(data => data.IsDelete == false).ToList();
        }

        public IList<MasterChef> ViewFromClient()
        {
            return Db.MasterChef.Where(data => data.IsDelete == false && data.IsActive == true).ToList();
        }
    }
}
