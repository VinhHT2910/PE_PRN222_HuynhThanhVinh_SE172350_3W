using DAL.Models;
using Microsoft.EntityFrameworkCore;
namespace DAL.Repositories
{
    public class PantherRepository : IPantherRepository
    {
        private readonly PantherDbContext _context;

        public PantherRepository(PantherDbContext context)
        {
            _context = context;
        }

        public PantherAccount GetAccountByEmail(string email)
        {
            return _context.PantherAccounts.FirstOrDefault(a => a.Email == email);
        }

        public IQueryable<PantherProfile> GetAllProfiles()
        {
            return _context.PantherProfiles.Include(p => p.PantherType);
        }

        // ... các method khác 
    }
}