using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using DAL.Repositories;
namespace BLL.Services
{
    public class PantherService : IPantherService
    {
        private readonly IPantherRepository _repository;

        public PantherService(IPantherRepository repository)
        {
            _repository = repository;
        }

        public PantherAccount Authenticate(string email, string password)
        {
            var account = _repository.GetAccountByEmail(email);

            if (account != null && account.Password == password)
                return account;
            return null;
        }
    }
}
