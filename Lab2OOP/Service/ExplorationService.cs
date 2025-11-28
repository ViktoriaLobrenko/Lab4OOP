using System;
using System.Text;
using StarWars.Repository;

namespace StarWars.Service
{
    public class ExplorationService
    {
        private readonly IPlayerRepository _playerRepo;
        private readonly IPlanetRepository _planetRepo;
        private static Random _rnd = new Random();

        public ExplorationService(IPlayerRepository playerRepo, IPlanetRepository planetRepo)
        {
            _playerRepo = playerRepo;
            _planetRepo = planetRepo;
        }

        public string ExplorePlanet(int playerId, int planetId)
        {
            var p = _playerRepo.GetById(playerId);
            var planet = _planetRepo.GetById(planetId);
            if (p == null || planet == null) throw new ArgumentException("Гравця або планету не знайдено");

            var sb = new StringBuilder();
            sb.AppendLine($"Експедицiя: {p.Name} -> {planet.Name} (Небезпека: {planet.DangerLevel})");

            int chance = 60 - planet.DangerLevel * 5 + (p.Rating / 10);
            int roll = _rnd.Next(100);
            if (roll < chance)
            {
                int reward = _rnd.Next(5, 30) + planet.DangerLevel * 2;
                p.Rating += reward;
                _playerRepo.Update(p);
                sb.AppendLine($"Успiх! Отримано рейтинг: +{reward}. Новий рейтинг: {p.Rating}");
            }
            else
            {
                int damage = _rnd.Next(5, 25) + planet.DangerLevel * 3;
                p.Health -= damage;
                if (p.Health < 0) p.Health = 0;
                _playerRepo.Update(p);
                sb.AppendLine($"Провал. {p.Name} отримав {damage} шкоди -> HP: {p.Health}");
            }

            return sb.ToString();
        }
    }
}
