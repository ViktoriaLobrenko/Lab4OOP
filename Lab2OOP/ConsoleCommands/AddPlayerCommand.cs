using System;
using StarWars.Service.Base;

namespace StarWars.ConsoleCommands
{
    public class AddPlayerCommand : IConsoleCommand
    {
        private readonly IPlayerService _playerService;
        private readonly StarWars.Data.StarWarsDbContext _db;
        public string Name => "players:add";
        public string[] Aliases => new[] { "add player", "player add" };
        public string Help => "players add <Name> <AccountTypeId> - додати гравця";

        public AddPlayerCommand(IPlayerService playerService, StarWars.Data.StarWarsDbContext db)
        {
            _playerService = playerService;
            _db = db;
        }

        public void Execute(string[] args)
        {
            if (args.Length < 3)
            {
                Console.WriteLine(Help);
                return;
            }

            var name = args[1];
            if (!int.TryParse(args[2], out int accountTypeId))
            {
                Console.WriteLine("Недійсний AccountTypeId");
                return;
            }

            var act = _db.AccountTypes.Find(a => a.Id == accountTypeId);
            if (act == null) { Console.WriteLine("AccountType не знайдено"); return; }

            var created = _playerService.Create(name, accountTypeId);
            Console.WriteLine($"Створено: {created.Id} - {created.Name} (Акаунт: {created.AccountType})");
        }
    }
}
