using System;
using StarWars.Service.Base;

namespace StarWars.ConsoleCommands
{
    public class AddEquipmentCommand : IConsoleCommand
    {
        private readonly IEquipmentService _equipmentService;
        public string Name => "equipments:add";
        public string[] Aliases => new[] { "add equipment" };
        public string Help => "equipments add <Name> <AttackBonus> <DefenseBonus> - додати екіпіровку";

        public AddEquipmentCommand(IEquipmentService equipmentService) => _equipmentService = equipmentService;
        public void Execute(string[] args)
        {
            if (args.Length < 4) { Console.WriteLine(Help); return; }
            var name = args[1]; if (!int.TryParse(args[2], out int atk)) { Console.WriteLine("AttackBonus повинен бути цілим числом"); return; }
            if (!int.TryParse(args[3], out int def)) { Console.WriteLine("DefenseBonus повинен бути цілим числом"); return; }
            var created = _equipmentService.Create(name, atk, def);
            Console.WriteLine($"Створене обладнання: {created.Id} - {created.Name}");
        }
    }
}
