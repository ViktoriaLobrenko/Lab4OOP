using System.Collections.Generic;
using System.Linq;
using StarWars.Data.Entities;
using StarWars.Repository;
using StarWars.Service.Base;
using StarWars.Service.Mappers;
using StarWars.Service.Views;

namespace StarWars.Service
{
    public class EquipmentService : IEquipmentService
    {
        private readonly IEquipmentRepository _equipRepo;
        public EquipmentService(IEquipmentRepository equipRepo) => _equipRepo = equipRepo;

        public EquipmentView Create(string name, int attackBonus, int defenseBonus)
        {
            var e = new EquipmentEntity { Name = name, AttackBonus = attackBonus, DefenseBonus = defenseBonus };
            var created = _equipRepo.Create(e);
            return EquipmentMapper.ToView(created);
        }

        public IEnumerable<EquipmentView> GetAll() => _equipRepo.GetAll().Select(EquipmentMapper.ToView).ToList();
    }
}
