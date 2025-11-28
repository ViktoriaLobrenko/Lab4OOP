using System;
using System.Collections.Generic;

namespace StarWars.ConsoleCommands
{
    public class HelpCommand : IConsoleCommand
    {
        private readonly IEnumerable<IConsoleCommand> _commands;
        public string Name => "help";
        public string[] Aliases => new[] { "h", "?" };
        public string Help => "help - показати допомогу";

        public HelpCommand(IEnumerable<IConsoleCommand> commands) => _commands = commands;
        public void Execute(string[] args)
        {
            Console.WriteLine("Доступнi команди:");
            foreach (var c in _commands) Console.WriteLine($" - {c.Help}");
        }
    }
}
