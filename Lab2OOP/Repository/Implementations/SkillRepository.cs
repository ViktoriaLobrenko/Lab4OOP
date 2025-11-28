using System.Collections.Generic;
using System.Linq;
using StarWars.Data;
using StarWars.Data.Entities;

namespace StarWars.Repository
{
    public class SkillRepository : ISkillRepository
    {
        private readonly StarWarsDbContext _db;
        public SkillRepository(StarWarsDbContext db) => _db = db;

        public SkillEntity Create(SkillEntity entity)
        {
            int nextId = (_db.Skills.Count == 0) ? 1 : _db.Skills.Max(x => x.Id) + 1;
            entity.Id = nextId;
            _db.Skills.Add(entity);
            return entity;
        }

        public void Delete(int id)
        {
            var e = GetById(id);
            if (e != null) _db.Skills.Remove(e);
        }

        public IEnumerable<SkillEntity> GetAll() => _db.Skills.ToList();

        public SkillEntity GetById(int id) => _db.Skills.FirstOrDefault(e => e.Id == id);

        public void Update(SkillEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Effect = entity.Effect;
                existing.Power = entity.Power;
            }
        }
    }
}
