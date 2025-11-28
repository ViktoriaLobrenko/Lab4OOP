using System.Collections.Generic;
using System.Linq;
using StarWars.Data;
using StarWars.Data.Entities;

namespace StarWars.Repository
{
    public class PlayerRelationsRepository
    {
        private readonly StarWarsDbContext _db;
        public PlayerRelationsRepository(StarWarsDbContext db) => _db = db;

        public IEnumerable<SkillEntity> GetSkillsForPlayer(int playerId)
        {
            var sIds = _db.PlayerSkills.Where(ps => ps.PlayerId == playerId).Select(ps => ps.SkillId).ToList();
            return _db.Skills.Where(s => sIds.Contains(s.Id)).ToList();
        }

        public IEnumerable<EquipmentEntity> GetEquipmentForPlayer(int playerId)
        {
            var eIds = _db.PlayerEquipments.Where(pe => pe.PlayerId == playerId).Select(pe => pe.EquipmentId).ToList();
            return _db.Equipments.Where(e => eIds.Contains(e.Id)).ToList();
        }

        public void AddSkillToPlayer(int playerId, int skillId)
        {
            if (!_db.PlayerSkills.Any(ps => ps.PlayerId == playerId && ps.SkillId == skillId))
            {
                _db.PlayerSkills.Add(new PlayerSkill { Id = _db.GetNextPlayerSkillId(), PlayerId = playerId, SkillId = skillId });
            }
        }

        public void AddEquipmentToPlayer(int playerId, int equipmentId)
        {
            if (!_db.PlayerEquipments.Any(pe => pe.PlayerId == playerId && pe.EquipmentId == equipmentId))
            {
                _db.PlayerEquipments.Add(new PlayerEquipment { Id = _db.GetNextPlayerEquipId(), PlayerId = playerId, EquipmentId = equipmentId });
            }
        }
    }
}
