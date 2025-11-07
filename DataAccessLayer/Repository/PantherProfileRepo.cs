using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class PantherProfileRepo
    {
        private readonly Su25pantherDbContext _context = new();
        public List<PantherProfile> GetAll()
        {
            return _context.PantherProfiles.Include(x => x.PantherType).ToList();
        }
        public PantherProfile? GetById(int id)
        {
            return _context.PantherProfiles.Include(x => x.PantherType).FirstOrDefault(p => p.PantherProfileId == id);
        }
        public PantherProfile Create(PantherProfile profile)
        {
            _context.PantherProfiles.Add(profile);
            _context.SaveChanges();
            return profile;
        }

        public void Delete(int id)
        {
            var profile = _context.PantherProfiles.FirstOrDefault(p => p.PantherProfileId == id);
            if (profile != null)
            {
                _context.PantherProfiles.Remove(profile);
                _context.SaveChanges();
            }

        }

        public void Update(PantherProfile profile)
        {
            var existingProfile = _context.PantherProfiles.FirstOrDefault(p => p.PantherProfileId == profile.PantherProfileId);

            _context.PantherProfiles.Update(profile);
            _context.SaveChanges();
        }
    }
}
