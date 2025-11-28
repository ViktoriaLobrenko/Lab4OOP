using System;
using StarWars.Service;

namespace StarWars.ConsoleCommands
{
    public class ExplorePlanetCommand : IConsoleCommand
    {
        private readonly ExplorationService _explore;
        public string Name => "planet:explore";
        public string[] Aliases => new[] { "explore", "planet explore" };
        public string Help => "planet explore <playerId> <planetId> - експедицiя на планету";

        public ExplorePlanetCommand(ExplorationService explore) => _explore = explore;
        public void Execute(string[] args)
        {
            if (args.Length < 3) { Console.WriteLine(Help); return; }
            if (!int.TryParse(args[1], out int p) || !int.TryParse(args[2], out int pl)) { Console.WriteLine("Ids повинен бути цілим"); return; }
            try { var log = _explore.ExplorePlanet(p, pl); Console.WriteLine(log); }
            catch (Exception ex) { Console.WriteLine($"Помилка: {ex.Message}"); }
        }
    }
}
