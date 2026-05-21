using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyEikTransfer.Services;

namespace CompanyEikTransfer.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ExcelService _excelService;
        private readonly CompanyMatchingService _matchingService;

        public IndexModel(ExcelService excelService, CompanyMatchingService matchingService)
        {
            _excelService = excelService;
            _matchingService = matchingService;
        }

        [BindProperty]
        public IFormFile? OldFile { get; set; }

        [BindProperty]
        public IFormFile? NewFile { get; set; }

        public IActionResult OnPost()
        {
            // Processing will be implemented later.
            return RedirectToPage("Result");
        }
    }
}
