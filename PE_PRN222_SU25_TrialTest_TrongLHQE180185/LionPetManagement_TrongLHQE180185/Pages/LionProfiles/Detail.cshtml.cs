using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using LionPetManagement_TrongLHQE180185.Repositories;
using LionPetManagement_TrongLHQE180185.Repositories.Entities;
using LionPetManagement_TrongLHQE180185.Services;

namespace LionPetManagement_TrongLHQE180185.Pages.LionProfiles
{
    public class DetailsModel : PageModel
    {
        private readonly ILionProfileService _pService;
        public DetailsModel(ILionProfileService pService)
        {
            _pService = pService;
        }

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
            else
            {
                LionProfile = lionprofile;
            }
            return Page();
        }
    }
}
