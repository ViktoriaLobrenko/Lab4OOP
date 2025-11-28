using StarWars.Data.Entities;
using StarWars.Service.Views;

namespace StarWars.Service.Mappers
{
    public static class EquipmentMapper
    {
        public static EquipmentView ToView(EquipmentEntity e)
        {
            if (e == null) return null;
            return new EquipmentView { Id = e.Id, Name = e.Name, AttackBonus = e.AttackBonus, DefenseBonus = e.DefenseBonus };
        }
    }
}
