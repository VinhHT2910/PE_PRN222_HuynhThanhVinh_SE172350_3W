using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PantherPeManagement_SE172350.Pages.Panthers
{
    public class IndexModel : PageModel
    {
        private readonly IPantherRepository _pantherRepository;
        public IndexModel(IPantherRepository pantherRepository)
        {
            _pantherRepository = pantherRepository;
        }

        public IList<PantherProfile> Panthers { get; private set; } = new List<PantherProfile>();

        public async Task OnGetAsync()
        {
            Panthers = await _pantherRepository.GetAllProfiles().ToListAsync();
        }
    }
}
