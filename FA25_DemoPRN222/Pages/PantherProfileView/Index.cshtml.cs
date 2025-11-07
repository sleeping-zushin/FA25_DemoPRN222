using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Models;
using BusinessLayer.Service;

namespace FA25_DemoPRN222.Pages.PantherProfileView
{
    public class IndexModel : PageModel
    {
        private readonly PantherProfileService _pantherProfileService = new();

        public IList<PantherProfile> PantherProfile { get; set; } = default!;

        // Page state exposed to the Razor view for Next/Prev links
        public int PageSize { get; set; } = 2;
        public int CurrentPage { get; set; } = 1;
        public string? SearchKeyword { get; set; }


        public async Task OnGetAsync([FromQuery(Name = "page")] int? page, string? keyword)
        {
            if (page.HasValue)
            {
                var pageNumber = Math.Max(1, page.Value);
                CurrentPage = pageNumber;
                var list = _pantherProfileService.GetAllProfiles(PageSize, pageNumber);
                PantherProfile = list;
            }
            else
            {
                CurrentPage = 1;
                PantherProfile = _pantherProfileService.GetAllProfiles(PageSize, 1);
            }
        }
    }
}
