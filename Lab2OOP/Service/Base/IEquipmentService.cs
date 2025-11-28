using StarWars.Service.Views;
using System.Collections.Generic;

namespace StarWars.Service.Base
{
    public interface IEquipmentService
    {
        IEnumerable<EquipmentView> GetAll();
        EquipmentView Create(string name, int attackBonus, int defenseBonus);
    }
}
