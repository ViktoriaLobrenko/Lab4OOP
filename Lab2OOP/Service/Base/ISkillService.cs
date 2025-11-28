using StarWars.Service.Views;
using System.Collections.Generic;

namespace StarWars.Service.Base
{
    public interface ISkillService
    {
        IEnumerable<SkillView> GetAll();
        SkillView Create(string name, string effect, int power);
    }
}
