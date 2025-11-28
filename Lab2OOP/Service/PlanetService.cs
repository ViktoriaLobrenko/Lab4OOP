using System.Collections.Generic;
using System.Linq;
using StarWars.Data.Entities;
using StarWars.Repository;
using StarWars.Service.Base;
using StarWars.Service.Mappers;
using StarWars.Service.Views;

namespace StarWars.Service
{
    public class PlanetService : IPlanetService
    {
        private readonly IPlanetRepository _planetRepo;
        public PlanetService(IPlanetRepository planetRepo) => _planetRepo = planetRepo;

        public PlanetView Create(string name, int danger, string desc)
        {
            var e = new PlanetEntity { Name = name, DangerLevel = danger, Description = desc };
            var created = _planetRepo.Create(e);
            return PlanetMapper.ToView(created);
        }

        public IEnumerable<PlanetView> GetAll() => _planetRepo.GetAll().Select(PlanetMapper.ToView).ToList();
    }
}
