using System.Collections.Generic;
using System.Linq;
using StarWars.Data.Entities;
using StarWars.Repository;
using StarWars.Service.Base;
using StarWars.Service.Mappers;
using StarWars.Service.Views;

namespace StarWars.Service
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepo;
        private readonly PlayerRelationsRepository _relationsRepo;
        private readonly StarWars.Data.StarWarsDbContext _db;

        public PlayerService(IPlayerRepository playerRepo, PlayerRelationsRepository relationsRepo, StarWars.Data.StarWarsDbContext db)
        {
            _playerRepo = playerRepo;
            _relationsRepo = relationsRepo;
            _db = db;
        }

        public PlayerView Create(string name, int accountTypeId)
        {
            var e = new PlayerEntity { Name = name, AccountTypeId = accountTypeId, Health = 100, Rating = 0 };
            var created = _playerRepo.Create(e);
            var account = _db.AccountTypes.FirstOrDefault(a => a.Id == accountTypeId);
            return PlayerMapper.ToView(created, account);
        }

        public IEnumerable<PlayerView> GetAll()
        {
            return _playerRepo.GetAll().Select(p => PlayerMapper.ToView(p, _db.AccountTypes.FirstOrDefault(a => a.Id == p.AccountTypeId))).ToList();
        }

        public PlayerView GetById(int id)
        {
            var p = _playerRepo.GetById(id);
            return PlayerMapper.ToView(p, _db.AccountTypes.FirstOrDefault(a => a.Id == p.AccountTypeId));
        }

        public IEnumerable<SkillView> GetSkills(int playerId)
        {
            return _relationsRepo.GetSkillsForPlayer(playerId).Select(SkillMapper.ToView).ToList();
        }

        public IEnumerable<EquipmentView> GetEquipment(int playerId)
        {
            return _relationsRepo.GetEquipmentForPlayer(playerId).Select(EquipmentMapper.ToView).ToList();
        }

        public void AddSkill(int playerId, int skillId) => _relationsRepo.AddSkillToPlayer(playerId, skillId);
        public void AddEquipment(int playerId, int equipmentId) => _relationsRepo.AddEquipmentToPlayer(playerId, equipmentId);
        public void UpdateRating(int id, int newRating) => _playerRepo.UpdateRating(id, newRating);
    }
}
