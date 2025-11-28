using System;
using System.Linq;
using System.Text;
using StarWars.Data.Entities;
using StarWars.Repository;

namespace StarWars.Service
{
    public class CombatService
    {
        private readonly IPlayerRepository _playerRepo;
        private readonly PlayerRelationsRepository _relations;
        private readonly StarWars.Data.StarWarsDbContext _db;
        private static Random _rnd = new Random();

        public CombatService(IPlayerRepository playerRepo, PlayerRelationsRepository relations, StarWars.Data.StarWarsDbContext db)
        {
            _playerRepo = playerRepo;
            _relations = relations;
            _db = db;
        }

        public string SimulateDuel(int p1Id, int p2Id, string duelType)
        {
            var p1 = _playerRepo.GetById(p1Id);
            var p2 = _playerRepo.GetById(p2Id);
            if (p1 == null || p2 == null) throw new ArgumentException("Player not found.");

            int h1 = p1.Health;
            int h2 = p2.Health;

            var skills1 = _relations.GetSkillsForPlayer(p1.Id).ToList();
            var skills2 = _relations.GetSkillsForPlayer(p2.Id).ToList();
            var eq1 = _relations.GetEquipmentForPlayer(p1.Id).ToList();
            var eq2 = _relations.GetEquipmentForPlayer(p2.Id).ToList();

            int stake = duelType?.ToLower() switch
            {
                "dark" => 100,
                "official" => 50,
                "training" => 5,
                _ => 10
            };

            var sb = new StringBuilder();
            sb.AppendLine($"Дуель ({duelType}) між {p1.Name} та {p2.Name} — ставка: {stake}");

            int maxTurns = 12;
            int turn = 0;

            while (h1 > 0 && h2 > 0 && turn < maxTurns)
            {
                turn++;
                int dmg1 = CalculateAttackDamage(p1, skills1, eq1);
                h2 -= dmg1;
                sb.AppendLine($"Хiд {turn}: {p1.Name} атакує i завдає {dmg1} -> {p2.Name}: {Math.Max(h2, 0)} HP");
                if (h2 <= 0) break;

                int dmg2 = CalculateAttackDamage(p2, skills2, eq2);
                h1 -= dmg2;
                sb.AppendLine($"Хiд {turn}: {p2.Name} атакує i завдає {dmg2} -> {p1.Name}: {Math.Max(h1, 0)} HP");
                if (h1 <= 0) break;
            }

            bool isDraw = false;
            PlayerEntity winner = null, loser = null;
            if (h1 > h2) { winner = p1; loser = p2; }
            else if (h2 > h1) { winner = p2; loser = p1; }
            else { isDraw = true; }

            if (!isDraw)
            {
                winner.Rating += stake;
                loser.Rating -= stake;
                if (loser.Rating < 0) loser.Rating = 0;
                _playerRepo.Update(winner);
                _playerRepo.Update(loser);

                sb.AppendLine($"\nПереможець: {winner.Name} (+{stake}) -> рейтинг: {winner.Rating}");
                sb.AppendLine($"Програвший: {loser.Name} (-{stake}) -> рейтинг: {loser.Rating}");
            }
            else sb.AppendLine("Дуель закiнчилась нiчиєю.");

            return sb.ToString();
        }

        private int CalculateAttackDamage(PlayerEntity p, System.Collections.Generic.List<SkillEntity> skills, System.Collections.Generic.List<EquipmentEntity> equips)
        {
            int baseDamage = 5 + (p.Rating / 50);
            int skillDamage = 0;
            if (skills != null && skills.Count > 0)
            {
                var s = skills[_rnd.Next(skills.Count)];
                skillDamage = s.Power + _rnd.Next(-2, 3);
            }
            int equipBonus = 0;
            if (equips != null && equips.Count > 0)
            {
                equipBonus = equips.Sum(e => e.AttackBonus);
            }

            int damage = baseDamage + skillDamage + equipBonus + _rnd.Next(-3, 4);
            if (_rnd.Next(100) < Math.Min(10 + p.Rating / 50, 40)) damage += _rnd.Next(5, 16);
            return Math.Max(0, damage);
        }
    }
}
