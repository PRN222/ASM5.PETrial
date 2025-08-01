using LionPetManagement_TrongLHQE180185.Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_TrongLHQE180185.Services
{
    public interface ILionProfileService
    {
        Task<List<LionProfile>> GetAllAsync();
        Task<LionProfile?> GetByIdAsync(int id);
        Task<(List<LionProfile> items, int totalPages)> SearchAsyncWithPagination(double? weight, string lionTypeName, int page = 1, int pageSize = 3);
        Task<int> CreateAsync(LionProfile entity);
        Task<int> UpdateAsync(LionProfile entity);
        Task<bool> RemoveAsync(LionProfile entity);
    }
}
