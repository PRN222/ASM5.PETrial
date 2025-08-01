using LionPetManagement_TrongLHQE180185.Repositories.Entities;
using LionPetManagement_TrongLHQE180185.Repositories.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LionPetManagement_TrongLHQE180185.Services
{
    public class LionTypeService : ILionTypeService
    {
        private readonly LionTypeRepo _lionTypeRepository;
        public LionTypeService()
        {
            _lionTypeRepository = new LionTypeRepo();
        }
        public Task<List<LionType>> GetAllAsync()
        {
            return _lionTypeRepository.GetAllAsync();
        }
    }
}
