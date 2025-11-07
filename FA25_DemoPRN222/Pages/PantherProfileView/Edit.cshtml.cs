using BusinessLayer.Service;
using BusinessLogicLayer.Service;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FA25_DemoPRN222.Pages.PantherProfileView
{
    public class EditModel : PageModel
    {
        private readonly PantherProfileService _pantherProfileService = new();
        private readonly PantherTypeService _pantherTypeService = new();
        private readonly PantherAccountService _pantherAccountService = new();

        [BindProperty]
        public PantherProfile PantherProfile { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pantherprofile =  _pantherProfileService.GetProfileById((int) id);
            if (pantherprofile == null)
            {
                return NotFound();
            }
            PantherProfile = pantherprofile;
            ViewData["AccountId"] = new SelectList(_pantherAccountService.GetAll(), "AccountId", "Email");
            ViewData["PantherTypeId"] = new SelectList(_pantherTypeService.GetAllTypes(), "PantherTypeId", "PantherTypeName");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // check if data is valid, if not, return to the same page, showing validation errors, and keeping the entered data
            if (string.IsNullOrEmpty(PantherProfile.Name))
            {
                ModelState.AddModelError("PantherProfile.Name", "Name is required.");
                return Page();
            }
            if (PantherProfile.Weight == null || PantherProfile.Weight <= 0)
            {
                ModelState.AddModelError("PantherProfile.Weight", "Weight must be a positive number.");
                return Page();
            }
            if (string.IsNullOrEmpty(PantherProfile.Characteristics))
            {
                ModelState.AddModelError("PantherProfile.Characteristics", "Characteristics is required.");
                return Page();
            }
            if (string.IsNullOrEmpty(PantherProfile.Warning))
            {
                ModelState.AddModelError("PantherProfile.Warning", "Warning is required.");
                return Page();
            }

            // panther name min 4 characters
            if (PantherProfile.Name.Length < 4)
            {
                ModelState.AddModelError("PantherProfile.Name", "Name must be at least 4 characters long.");
                return Page();
            }

            // each word of panther name starts with uppercase letter
            // cach 1, dung LINQ
            if (PantherProfile.Name.Split(" ").Any(word => !char.IsUpper(word[0])))
            {
                ModelState.AddModelError("PantherProfile.Name", "Each word in the name must start with an uppercase letter.");
                return Page();
            }

            // Cach 2, dung vong for

            //var words = PantherProfile.Name.Split(" ");
            //foreach (var word in words)
            //{
            //    if (word.Any(ch => !char.IsLetterOrDigit(ch)))
            //    {
            //        ModelState.AddModelError("PantherProfile.Name", "Name cannot contain special characters.");
            //        return Page();
            //    }
            //}
            //cannot contain special characters # @ & , 

            // weight must be greater than 90
            if (PantherProfile.Weight <= 90)
            {
                ModelState.AddModelError("PantherProfile.Weight", "Weight must be greater than 90.");
                return Page();
            }


            _pantherProfileService.UpdateProfile(PantherProfile);

            return RedirectToPage("./Index");
        }

    }
}
