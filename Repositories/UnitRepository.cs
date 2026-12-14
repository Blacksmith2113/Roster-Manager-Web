using WebApp.Model;

namespace WebApp.Repositories {
    public class UnitRepository : IUnitRepository {
        private readonly AppDbContext _dbContext;

        public UnitRepository(AppDbContext dbContext) {
            _dbContext = dbContext;
        }

        public bool Create(Unit unit) {
            _dbContext.Units.Add(unit);
            return _dbContext.SaveChanges() == 1;
        }

        public List<Unit> ReadAll() {
            return _dbContext.Units.ToList();
        }

        public Unit? Read(int id) {
            return _dbContext.Units.Find(id);
        }

        public bool Update(Unit unit) {
            var existing = _dbContext.Units.Find(unit.Id);
            if (existing is null) {
                return false;
            }

            existing.Name = unit.Name;
            existing.Points = unit.Points;
            existing.Image = unit.Image;
            existing.Category = unit.Category;
            existing.Rules = unit.Rules;

            // Saving unchanged data is still a successful update.
            _dbContext.SaveChanges();
            return true;
        }

        public bool Delete(int id) {
            var existing = _dbContext.Units.Find(id);
            if (existing is null) {
                return false;
            }

            _dbContext.Units.Remove(existing);
            return _dbContext.SaveChanges() == 1;
        }
    }
}
