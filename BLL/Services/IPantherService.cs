using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
namespace BLL.Services
{


    public interface IPantherService
    {
        public PantherAccount Authenticate(string email, string password);
        // Sau thêm methods 
    }
}