using System.Collections.Generic;
using System.Linq;
using StarWars.Data;
using StarWars.Data.Entities;

namespace StarWars.Repository
{
    public class EquipmentRepository : IEquipmentRepository
    {
        private readonly StarWarsDbContext _db;
        public EquipmentRepository(StarWarsDbContext db) => _db = db;

        public EquipmentEntity Create(EquipmentEntity entity)
        {
            int nextId = (_db.Equipments.Count == 0) ? 1 : _db.Equipments.Max(x => x.Id) + 1;
            entity.Id = nextId;
            _db.Equipments.Add(entity);
            return entity;
        }

        public void Delete(int id)
        {
            var e = GetById(id);
            if (e != null) _db.Equipments.Remove(e);
        }

        public IEnumerable<EquipmentEntity> GetAll() => _db.Equipments.ToList();

        public EquipmentEntity GetById(int id) => _db.Equipments.FirstOrDefault(e => e.Id == id);

        public void Update(EquipmentEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.AttackBonus = entity.AttackBonus;
                existing.DefenseBonus = entity.DefenseBonus;
            }
        }
    }
}
