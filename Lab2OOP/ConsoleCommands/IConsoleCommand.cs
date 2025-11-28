namespace StarWars.ConsoleCommands
{
    public interface IConsoleCommand
    {
        string Name { get; }
        string[] Aliases { get; }
        string Help { get; }
        void Execute(string[] args);
    }
}
