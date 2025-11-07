using DataAccessLayer.Models;
using DataAccessLayer.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class PantherTypeService
    {
        private readonly PantherTypeRepo _repo = new();
        public List<PantherType> GetAllTypes()
        {
            return _repo.GetAll();
        }
    }
}
