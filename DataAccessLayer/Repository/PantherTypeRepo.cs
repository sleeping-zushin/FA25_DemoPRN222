using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class PantherTypeRepo
    {
        private readonly Su25pantherDbContext _context = new();
        public List<PantherType> GetAll()
        {
            return _context.PantherTypes.ToList();
        }
        public PantherType? GetById(int id)
        {
            return _context.PantherTypes.FirstOrDefault(t => t.PantherTypeId == id);
        }
    }
}
