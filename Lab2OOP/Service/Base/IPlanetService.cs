using StarWars.Service.Views;
using System.Collections.Generic;

namespace StarWars.Service.Base
{
    public interface IPlanetService
    {
        IEnumerable<PlanetView> GetAll();
        PlanetView Create(string name, int danger, string desc);
    }
}
