using System;
using StarWars.Service.Base;

namespace StarWars.ConsoleCommands
{
    public class ListPlayersCommand : IConsoleCommand
    {
        private readonly IPlayerService _playerService;
        public string Name => "players:list";
        public string[] Aliases => new[] { "players", "list players" };
        public string Help => "players list - показати всiх гравцiв";

        public ListPlayersCommand(IPlayerService playerService) => _playerService = playerService;

        public void Execute(string[] args)
        {
            Console.WriteLine("Гравці:");
            foreach (var p in _playerService.GetAll())
            {
                Console.WriteLine($"{p.Id}: {p.Name} (Акаунт: {p.AccountType}) - Рейтинг: {p.Rating}, Здоров'я: {p.Health}");
            }
        }
    }
}
