using WebApp.Model;

namespace WebApp.Repositories {
    public interface IUnitRepository {
        bool Create(Unit unit);
        List<Unit> ReadAll();
        /// <returns>The unit, or null when no unit has this id.</returns>
        Unit? Read(int id);
        bool Update(Unit unit);
        bool Delete(int id);
    }
}
