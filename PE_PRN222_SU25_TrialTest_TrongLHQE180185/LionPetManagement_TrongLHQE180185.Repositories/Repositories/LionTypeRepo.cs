using LionPetManagement_TrongLHQE180185.Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_TrongLHQE180185.Repositories.Repositories
{

    public class LionTypeRepo : GenericRepository<LionType>
    {
        public LionTypeRepo() { }
        public LionTypeRepo(Su25lionDbContext context) => _context = context;
    }
}
