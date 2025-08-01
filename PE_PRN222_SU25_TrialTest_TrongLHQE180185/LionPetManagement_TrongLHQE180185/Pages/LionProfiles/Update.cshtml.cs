using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LionPetManagement_TrongLHQE180185.Repositories;
using LionPetManagement_TrongLHQE180185.Repositories.Entities;
using LionPetManagement_TrongLHQE180185.Services;
using Microsoft.AspNetCore.Authorization;

namespace LionPetManagement_TrongLHQE180185.Pages.LionProfiles
{
    [Authorize(Roles = "2")]
    public class EditModel : PageModel
    {
        private readonly ILionProfileService _pService;
        private readonly ILionTypeService _tService;
        public EditModel(ILionProfileService pService, ILionTypeService tService)
        {
            _pService = pService;
            _tService = tService;
        }

        [BindProperty]
        public LionProfile LionProfile { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lionprofile = await _pService.GetByIdAsync(id.Value);
            if (lionprofile == null)
            {
                return NotFound();
            }
            LionProfile = lionprofile;
            ViewData["LionTypeId"] = new SelectList(await _tService.GetAllAsync(), "LionTypeId", "LionTypeName");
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

            var result = await _pService.CreateAsync(LionProfile);

            if (result <= 0)
            {
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
