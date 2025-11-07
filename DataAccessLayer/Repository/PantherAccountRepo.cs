using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class PantherAccountRepo
    {
        private readonly Su25pantherDbContext _context = new();

        public PantherAccount? GetAccountByUsername(string username)
        {
            return _context.PantherAccounts.FirstOrDefault(a => a.UserName == username);
        }

        public List<PantherAccount> GetAll()
        {
            return _context.PantherAccounts.ToList();
        }


    }
}
