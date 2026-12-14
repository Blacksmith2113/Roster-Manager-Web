using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Model;
using WebApp.Repositories;

namespace WebApp.Pages
{
    public class UnitListModel : PageModel {

        private readonly IUnitRepository _unitRepository;

        public List<Unit> Units { get; private set; } = new();

        // Units are grouped by category (in the order from UnitCategories), then sorted by name.
        public IEnumerable<Unit> OrderedUnits => Units
            .OrderBy(u => UnitCategories.SortOrder(u.Category))
            .ThenBy(u => u.Name);

        public UnitListModel(IUnitRepository unitRepository) {
            _unitRepository = unitRepository;
        }

        public void OnGet() {
            Units = _unitRepository.ReadAll();
        }

        public IActionResult OnPostDelete(int id) {
            if (!_unitRepository.Delete(id)) {
                return NotFound();
            }

            return RedirectToPage();
        }
    }
}
