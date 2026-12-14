using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Helpers;
using WebApp.Model;
using WebApp.Repositories;

namespace WebApp.Pages
{
    public class CreateModel : PageModel
    {
        private readonly IUnitRepository _unitRepository;

        public CreateModel(IUnitRepository unitRepository) {
            _unitRepository = unitRepository;
        }

        [BindProperty]
        public Unit Unit { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost() {
            if (ImageFile is not null) {
                string? imageError = ImageHelper.Validate(ImageFile);
                if (imageError is not null) {
                    ModelState.AddModelError(nameof(ImageFile), imageError);
                }
            }

            if (!ModelState.IsValid) {
                return Page();
            }

            if (ImageFile is not null) {
                Unit.Image = ImageHelper.ToBytes(ImageFile);
            }

            if (_unitRepository.Create(Unit)) {
                return RedirectToPage("/UnitList");
            }

            ModelState.AddModelError(string.Empty, "The unit could not be saved. Try again.");
            return Page();
        }
    }
}
