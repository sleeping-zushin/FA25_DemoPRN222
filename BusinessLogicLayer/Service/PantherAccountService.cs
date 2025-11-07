using DataAccessLayer;
using DataAccessLayer.Models;
using DataAccessLayer.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Service
{
    public class PantherAccountService
    {
        private readonly PantherAccountRepo _repo = new();

        public PantherAccount? Login(string username, string password)
        {
            var account = _repo.GetAccountByUsername(username);
            if (account != null && account.Password == password)
            {
                // Business logic can be added here if needed
                return account;
            }
            else {
                //throw Exception("Invalid username or password");
                return null;
            }
        }
        public List<PantherAccount> GetAll()
        {
            return _repo.GetAll();
        }
    }
}
