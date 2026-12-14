using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Helpers;
using WebApp.Model;
using WebApp.Repositories;

namespace WebApp.Pages
{
    public class EditModel : PageModel
    {
        private readonly IUnitRepository _unitRepository;

        public EditModel(IUnitRepository unitRepository) {
            _unitRepository = unitRepository;
        }

        [BindProperty]
        public Unit Unit { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        /// <summary>Set by the "Remove" button to delete the current picture.</summary>
        [BindProperty]
        public bool RemoveImage { get; set; }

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

        public IActionResult OnPost()
        {
            var existing = _unitRepository.Read(Unit.Id);
            if (existing is null)
            {
                return NotFound();
            }

            if (ImageFile is not null)
            {
                string? imageError = ImageHelper.Validate(ImageFile);
                if (imageError is not null)
                {
                    ModelState.AddModelError(nameof(ImageFile), imageError);
                }
            }

            if (!ModelState.IsValid)
            {
                // Show the picture that is saved, so it doesn't disappear from the form.
                Unit.Image = existing.Image;
                return Page();
            }

            if (ImageFile is not null)
            {
                Unit.Image = ImageHelper.ToBytes(ImageFile);
            }
            else if (RemoveImage)
            {
                Unit.Image = null;
            }
            else
            {
                Unit.Image = existing.Image;
            }

            if (_unitRepository.Update(Unit))
            {
                return RedirectToPage("/UnitList");
            }

            ModelState.AddModelError(string.Empty, "The unit could not be saved. Try again.");
            return Page();
        }
    }
}
