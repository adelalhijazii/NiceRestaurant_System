namespace NiceRestaurant.Models.Repository
{
    public class MasterEventsImagesRepository : IRepository<MasterEventsImages>
    {
        public MasterEventsImagesRepository(AppDbContext _db)
        {
            Db = _db;
        }

        public AppDbContext Db { get; }

        public void Active(int id, MasterEventsImages entity)
        {
            MasterEventsImages data = Find(id);
            data.IsActive = !data.IsActive;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public void Add(MasterEventsImages entity)
        {
            entity.IsActive = true;
            Db.MasterEventsImages.Add(entity);
            Db.SaveChanges();
        }

        public void Delete(int id, MasterEventsImages entity)
        {
            MasterEventsImages data = Find(id);
            data.IsActive = false;
            data.IsDelete = true;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public MasterEventsImages Find(int id)
        {
            var data = Db.MasterEventsImages.SingleOrDefault(x => x.MasterEventsImagesId == id);
            return data;
        }

        public void Update(int id, MasterEventsImages entity)
        {
            Db.MasterEventsImages.Update(entity);
            Db.SaveChanges();
        }

        public IList<MasterEventsImages> View()
        {
            return Db.MasterEventsImages.Where(data => data.IsDelete == false).ToList();
        }

        public IList<MasterEventsImages> ViewFromClient()
        {
            return Db.MasterEventsImages.Where(data => data.IsDelete == false && data.IsActive == true).ToList();
        }
    }
}
