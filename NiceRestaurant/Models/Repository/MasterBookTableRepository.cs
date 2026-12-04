namespace NiceRestaurant.Models.Repository
{
    public class MasterBookTableRepository : IRepository<MasterBookTable>
    {
        public MasterBookTableRepository(AppDbContext _db)
        {
            Db = _db;
        }

        public AppDbContext Db { get; }

        public void Active(int id, MasterBookTable entity)
        {
            MasterBookTable data = Find(id);
            data.IsActive = !data.IsActive;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public void Add(MasterBookTable entity)
        {
            entity.IsActive = true;
            Db.MasterBookTable.Add(entity);
            Db.SaveChanges();
        }

        public void Delete(int id, MasterBookTable entity)
        {
            MasterBookTable data = Find(id);
            data.IsActive = false;
            data.IsDelete = true;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public MasterBookTable Find(int id)
        {
            var data = Db.MasterBookTable.SingleOrDefault(x => x.MasterBookTableId == id);
            return data;
        }

        public void Update(int id, MasterBookTable entity)
        {
            Db.MasterBookTable.Update(entity);
            Db.SaveChanges();
        }

        public IList<MasterBookTable> View()
        {
            return Db.MasterBookTable.Where(data => data.IsDelete == false).ToList();
        }

        public IList<MasterBookTable> ViewFromClient()
        {
            return Db.MasterBookTable.Where(data => data.IsDelete == false && data.IsActive == true).ToList();
        }
    }
}
