using System.Collections.Generic;
using System.Linq;
using StarWars.Data;
using StarWars.Data.Entities;
using StarWars.Repository.Base;

namespace StarWars.Repository
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly StarWarsDbContext _db;
        public PlayerRepository(StarWarsDbContext db) => _db = db;

        public PlayerEntity Create(PlayerEntity entity)
        {
            int nextId = (_db.Players.Count == 0) ? 1 : _db.Players.Max(x => x.Id) + 1;
            entity.Id = nextId;
            _db.Players.Add(entity);
            return entity;
        }

        public void Delete(int id)
        {
            var e = GetById(id);
            if (e != null) _db.Players.Remove(e);
        }

        public IEnumerable<PlayerEntity> GetAll() => _db.Players.ToList();

        public PlayerEntity GetById(int id) => _db.Players.FirstOrDefault(p => p.Id == id);

        public IEnumerable<PlayerEntity> FindByAccountType(int accountTypeId) => _db.Players.Where(p => p.AccountTypeId == accountTypeId).ToList();

        public void Update(PlayerEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.AccountTypeId = entity.AccountTypeId;
                existing.Health = entity.Health;
                existing.Rating = entity.Rating;
                existing.SkillIds = new System.Collections.Generic.List<int>(entity.SkillIds);
                existing.EquipmentIds = new System.Collections.Generic.List<int>(entity.EquipmentIds);
            }
        }

        public void UpdateRating(int playerId, int newRating)
        {
            var p = GetById(playerId);
            if (p != null) p.Rating = newRating < 0 ? 0 : newRating;
        }
    }
}
