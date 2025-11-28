using System;
using StarWars.Service.Base;

namespace StarWars.ConsoleCommands
{
    public class AddSkillCommand : IConsoleCommand
    {
        private readonly ISkillService _skillService;
        public string Name => "skills:add";
        public string[] Aliases => new[] { "add skill" };
        public string Help => "skills add <Name> <Effect> <Power> - додати навичку";

        public AddSkillCommand(ISkillService skillService) => _skillService = skillService;
        public void Execute(string[] args)
        {
            if (args.Length < 4) { Console.WriteLine(Help); return; }
            var name = args[1]; var effect = args[2]; if (!int.TryParse(args[3], out int power)) { Console.WriteLine("Power повинне бути цілим"); return; }
            var created = _skillService.Create(name, effect, power);
            Console.WriteLine($"Створені скіли: {created.Id} - {created.Name}");
        }
    }
}
