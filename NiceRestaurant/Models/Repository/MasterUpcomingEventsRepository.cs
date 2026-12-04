namespace NiceRestaurant.Models.Repository
{
    public class MasterUpcomingEventsRepository : IRepository<MasterUpcomingEvents>
    {
        public MasterUpcomingEventsRepository(AppDbContext _db)
        {
            Db = _db;
        }

        public AppDbContext Db { get; }

        public void Active(int id, MasterUpcomingEvents entity)
        {
            MasterUpcomingEvents data = Find(id);
            data.IsActive = !data.IsActive;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public void Add(MasterUpcomingEvents entity)
        {
            entity.IsActive = true;
            Db.MasterUpcomingEvents.Add(entity);
            Db.SaveChanges();
        }

        public void Delete(int id, MasterUpcomingEvents entity)
        {
            MasterUpcomingEvents data = Find(id);
            data.IsActive = false;
            data.IsDelete = true;
            data.EditUser = entity.EditUser;
            data.EditDate = entity.EditDate;
            Update(id, data);
        }

        public MasterUpcomingEvents Find(int id)
        {
            var data = Db.MasterUpcomingEvents.SingleOrDefault(x => x.MasterUpcomingEventsId == id);
            return data;
        }

        public void Update(int id, MasterUpcomingEvents entity)
        {
            Db.MasterUpcomingEvents.Update(entity);
            Db.SaveChanges();
        }

        public IList<MasterUpcomingEvents> View()
        {
            return Db.MasterUpcomingEvents.Where(data => data.IsDelete == false).ToList();
        }

        public IList<MasterUpcomingEvents> ViewFromClient()
        {
            return Db.MasterUpcomingEvents.Where(data => data.IsDelete == false && data.IsActive == true).ToList();
        }
    }
}
