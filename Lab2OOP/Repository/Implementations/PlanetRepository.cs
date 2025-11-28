using System.Collections.Generic;
using System.Linq;
using StarWars.Data;
using StarWars.Data.Entities;

namespace StarWars.Repository
{
    public class PlanetRepository : IPlanetRepository
    {
        private readonly StarWarsDbContext _db;
        public PlanetRepository(StarWarsDbContext db) => _db = db;

        public PlanetEntity Create(PlanetEntity entity)
        {
            int nextId = (_db.Planets.Count == 0) ? 1 : _db.Planets.Max(x => x.Id) + 1;
            entity.Id = nextId;
            _db.Planets.Add(entity);
            return entity;
        }

        public void Delete(int id)
        {
            var e = GetById(id);
            if (e != null) _db.Planets.Remove(e);
        }

        public IEnumerable<PlanetEntity> GetAll() => _db.Planets.ToList();

        public PlanetEntity GetById(int id) => _db.Planets.FirstOrDefault(e => e.Id == id);

        public void Update(PlanetEntity entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.DangerLevel = entity.DangerLevel;
                existing.Description = entity.Description;
            }
        }
    }
}
