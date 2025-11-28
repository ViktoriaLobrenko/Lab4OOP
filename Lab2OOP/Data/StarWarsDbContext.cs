using System.Collections.Generic;
using StarWars.Data.Entities;

namespace StarWars.Data
{
    public class StarWarsDbContext
    {
        public List<AccountTypeEntity> AccountTypes { get; set; }
        public List<PlayerEntity> Players { get; set; }
        public List<GameEntity> Games { get; set; }
        public List<RatingEntity> Ratings { get; set; }
        public List<EquipmentEntity> Equipments { get; set; }
        public List<SkillEntity> Skills { get; set; }
        public List<PlanetEntity> Planets { get; set; }
        public List<PlayerSkill> PlayerSkills { get; set; }
        public List<PlayerEquipment> PlayerEquipments { get; set; }

        private int _playerSkillId = 1;
        private int _playerEquipId = 1;

        public StarWarsDbContext()
        {
            AccountTypes = new List<AccountTypeEntity>();
            Players = new List<PlayerEntity>();
            Games = new List<GameEntity>();
            Ratings = new List<RatingEntity>();
            Equipments = new List<EquipmentEntity>();
            Skills = new List<SkillEntity>();
            Planets = new List<PlanetEntity>();
            PlayerSkills = new List<PlayerSkill>();
            PlayerEquipments = new List<PlayerEquipment>();

            Seed();
        }

        private void Seed()
        {
            AccountTypes.Add(new AccountTypeEntity { Id = 1, Type = AccountTypeEnum.JediOrder, Description = "Protectors of peace" });
            AccountTypes.Add(new AccountTypeEntity { Id = 2, Type = AccountTypeEnum.GalacticEmpire, Description = "Empire forces" });
            AccountTypes.Add(new AccountTypeEntity { Id = 3, Type = AccountTypeEnum.RebelAlliance, Description = "Freedom fighters" });

            Players.Add(new PlayerEntity { Id = 1, Name = "Luke Skywalker", AccountTypeId = 1, Health = 100, Rating = 300 });
            Players.Add(new PlayerEntity { Id = 2, Name = "Darth Vader", AccountTypeId = 2, Health = 120, Rating = 500 });
            Players.Add(new PlayerEntity { Id = 3, Name = "Han Solo", AccountTypeId = 3, Health = 95, Rating = 220 });

            Skills.Add(new SkillEntity { Id = 1, Name = "Force Push", Effect = "шкода", Power = 25 });
            Skills.Add(new SkillEntity { Id = 2, Name = "Force Heal", Effect = "зцілення", Power = 20 });
            Skills.Add(new SkillEntity { Id = 3, Name = "Lightsaber Strike", Effect = "шкода", Power = 30 });

            Equipments.Add(new EquipmentEntity { Id = 1, Name = "Lightsaber", AttackBonus = 15, DefenseBonus = 5 });
            Equipments.Add(new EquipmentEntity { Id = 2, Name = "Blaster", AttackBonus = 10, DefenseBonus = 2 });

            Games.Add(new GameEntity { Id = 1, Title = "Battle of Yavin", Description = "Масштабна битва" });
            Games.Add(new GameEntity { Id = 2, Title = "Dagobah Training", Description = "Тренувальна сесія" });

            Planets.Add(new PlanetEntity { Id = 1, Name = "Dagobah", DangerLevel = 2, Description = "Swampy and mysterious" });
            Planets.Add(new PlanetEntity { Id = 2, Name = "Mustafar", DangerLevel = 9, Description = "Volcanic world" });
            Planets.Add(new PlanetEntity { Id = 3, Name = "Yavin IV", DangerLevel = 5, Description = "Jungle moon" });

            // Relations
            PlayerSkills.Add(new PlayerSkill { Id = _playerSkillId++, PlayerId = 1, SkillId = 1 }); // Luke - Force Push
            PlayerSkills.Add(new PlayerSkill { Id = _playerSkillId++, PlayerId = 1, SkillId = 2 }); // Luke - Heal
            PlayerSkills.Add(new PlayerSkill { Id = _playerSkillId++, PlayerId = 2, SkillId = 3 }); // Vader - Lightsaber

            PlayerEquipments.Add(new PlayerEquipment { Id = _playerEquipId++, PlayerId = 1, EquipmentId = 1 });
            PlayerEquipments.Add(new PlayerEquipment { Id = _playerEquipId++, PlayerId = 2, EquipmentId = 1 });
        }

        public int GetNextPlayerSkillId() => _playerSkillId++;
        public int GetNextPlayerEquipId() => _playerEquipId++;
    }
}
