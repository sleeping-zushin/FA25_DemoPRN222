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
    /*
        PSEUDOCODE / PLAN:
        - Retrieve all profiles from repository (handle null by using empty list).
        - Normalize pageSize:
            - If pageSize <= 0, set a sensible default (e.g. 10).
        - Compute total item count.
        - If total is 0:
            - There are no items, return an empty list.
            - Treat maxPage as 1 for bounds calculation so callers expecting a last page won't crash.
        - Compute maxPage = ceiling(total / pageSize).
        - Clamp pageNumber into [1, maxPage]. If pageNumber > maxPage, use maxPage.
        - Return the slice: Skip((pageNumber-1) * pageSize).Take(pageSize).ToList().
        - This ensures requests beyond available pages return the last page's items (or empty list if none).
        */

    public class PantherProfileService
    {
        private readonly PantherProfileRepo _repo = new();
        public List<PantherProfile> GetAllProfiles()
        {
            return _repo.GetAll();
        }

        public List<PantherProfile> GetAllProfiles(int pageSize, int pageNumber)
        {
            var all = _repo.GetAll() ?? new List<PantherProfile>();

            // Normalize pageSize to a sensible default
            if (pageSize <= 0)
            {
                pageSize = 10;
            }

            var total = all.Count;

            if (total == 0)
            {
                // No items - return empty list. Treat max page as 1 for clamping behavior.
                return new List<PantherProfile>();
            }

            var maxPage = (int)Math.Ceiling(total / (double)pageSize);
            if (maxPage < 1) maxPage = 1;

            if (pageNumber < 1) pageNumber = 1;
            if (pageNumber > maxPage) pageNumber = maxPage;


            return all.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        }

        public PantherProfile? GetProfileById(int id)
        {
            return _repo.GetById(id);
        }
        public PantherProfile CreateProfile(PantherProfile profile)
        {
            // Business logic can be added here if needed
            return _repo.Create(profile);
        }
        public void DeleteProfile(int id)
        {
            // Business logic can be added here if needed
            _repo.Delete(id);
        }
        public void UpdateProfile(PantherProfile profile)
        {
            // Business logic can be added here if needed
            _repo.Update(profile);
        }
    }
}
