using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Model;
using WebApp.Repositories;

namespace WebApp.Pages
{
    public class ViewModel : PageModel
    {
        private readonly IUnitRepository _unitRepository;

        public ViewModel(IUnitRepository unitRepository) {
            _unitRepository = unitRepository;
        }

        public Unit Unit { get; private set; } = new();

        public IActionResult OnGet(int id)
        {
            var unit = _unitRepository.Read(id);
            if (unit is null)
            {
                return NotFound();
            }

            Unit = unit;
            return Page();
        }
    }
}
