using DAL.Models;

namespace DAL.Repositories
{
    public interface IPantherRepository
    {
        PantherAccount GetAccountByEmail(string email);
        IQueryable<PantherProfile> GetAllProfiles();
        // Sau sẽ thêm methods khác 
    }
}
