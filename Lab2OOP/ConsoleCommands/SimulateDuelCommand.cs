using System;
using StarWars.Service;

namespace StarWars.ConsoleCommands
{
    public class SimulateDuelCommand : IConsoleCommand
    {
        private readonly CombatService _combat;
        public string Name => "duel:simulate";
        public string[] Aliases => new[] { "duel", "simulate duel" };
        public string Help => "duel simulate <player1Id> <player2Id> <type> - симуляцiя дуелi";

        public SimulateDuelCommand(CombatService combat) => _combat = combat;
        public void Execute(string[] args)
        {
            if (args.Length < 4) { Console.WriteLine(Help); return; }
            if (!int.TryParse(args[1], out int p1) || !int.TryParse(args[2], out int p2)) { Console.WriteLine("Ids повинен бути цілим"); return; }
            var type = args[3];
            try { var log = _combat.SimulateDuel(p1, p2, type); Console.WriteLine(log); }
            catch (Exception ex) { Console.WriteLine($"Помилка: {ex.Message}"); }
        }
    }
}
