using LionPetManagement_TrongLHQE180185.Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_TrongLHQE180185.Services
{
    public interface ILionTypeService
    {
        Task<List<LionType>> GetAllAsync();
    }
}
