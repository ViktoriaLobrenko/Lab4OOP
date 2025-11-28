using System.Collections.Generic;
using System.Linq;
using StarWars.Data.Entities;
using StarWars.Repository;
using StarWars.Service.Base;
using StarWars.Service.Mappers;
using StarWars.Service.Views;

namespace StarWars.Service
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _skillRepo;
        public SkillService(ISkillRepository skillRepo) => _skillRepo = skillRepo;

        public SkillView Create(string name, string effect, int power)
        {
            var e = new SkillEntity { Name = name, Effect = effect, Power = power };
            var created = _skillRepo.Create(e);
            return SkillMapper.ToView(created);
        }

        public IEnumerable<SkillView> GetAll() => _skillRepo.GetAll().Select(SkillMapper.ToView).ToList();
    }
}
