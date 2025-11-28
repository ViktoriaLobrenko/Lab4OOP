using StarWars.Data.Entities;
using StarWars.Service.Views;

namespace StarWars.Service.Mappers
{
    public static class PlanetMapper
    {
        public static PlanetView ToView(PlanetEntity e)
        {
            if (e == null) return null;
            return new PlanetView { Id = e.Id, Name = e.Name, DangerLevel = e.DangerLevel, Description = e.Description };
        }
    }
}
