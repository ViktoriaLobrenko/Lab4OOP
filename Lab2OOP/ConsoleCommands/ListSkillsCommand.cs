using System;
using StarWars.Service.Base;

namespace StarWars.ConsoleCommands
{
    public class ListSkillsCommand : IConsoleCommand
    {
        private readonly ISkillService _skillService;
        public string Name => "skills:list";
        public string[] Aliases => new[] { "skills", "list skills" };
        public string Help => "skills list - показати навички";

        public ListSkillsCommand(ISkillService skillService) => _skillService = skillService;
        public void Execute(string[] args)
        {
            Console.WriteLine("Навички:");
            foreach (var s in _skillService.GetAll()) Console.WriteLine($"{s.Id}: {s.Name} ({s.Effect}) - Power: {s.Power}");
        }
    }
}
