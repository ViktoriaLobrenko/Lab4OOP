using System;

namespace StarWars.ConsoleCommands
{
    public class ExitCommand : IConsoleCommand
    {
        public string Name => "exit";
        public string[] Aliases => new[] { "quit" };
        public string Help => "exit - вийти з програми";
        public void Execute(string[] args) { Console.WriteLine("Вихiд..."); Environment.Exit(0); }
    }
}
