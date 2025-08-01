using LionPetManagement_TrongLHQE180185.Repositories.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_TrongLHQE180185.Repositories.Repositories
{
    public class LionAccountRepo : GenericRepository<LionAccount>
    {
        public LionAccountRepo() { }
        public LionAccountRepo(Su25lionDbContext context) => _context = context;

        public async Task<LionAccount> GetUserAccountAsync(string email, string password)
            => await _context.LionAccounts.FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
    }
}
