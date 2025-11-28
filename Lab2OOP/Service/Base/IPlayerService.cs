using StarWars.Service.Views;
using System.Collections.Generic;

namespace StarWars.Service.Base
{
    public interface IPlayerService
    {
        IEnumerable<PlayerView> GetAll();
        PlayerView GetById(int id);
        PlayerView Create(string name, int accountTypeId);
        void UpdateRating(int id, int newRating);
        IEnumerable<SkillView> GetSkills(int playerId);
        IEnumerable<EquipmentView> GetEquipment(int playerId);
        void AddSkill(int playerId, int skillId);
        void AddEquipment(int playerId, int equipmentId);
    }
}
