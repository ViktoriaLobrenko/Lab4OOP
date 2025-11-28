using System;
using StarWars.Service.Base;

namespace StarWars.ConsoleCommands
{
    public class ListEquipmentsCommand : IConsoleCommand
    {
        private readonly IEquipmentService _equipmentService;
        public string Name => "equipments:list";
        public string[] Aliases => new[] { "equipments", "list equipments" };
        public string Help => "equipments list - показати екiпiровку";

        public ListEquipmentsCommand(IEquipmentService equipmentService) => _equipmentService = equipmentService;
        public void Execute(string[] args)
        {
            Console.WriteLine("Екiпiровка:");
            foreach (var e in _equipmentService.GetAll()) Console.WriteLine($"{e.Id}: {e.Name} - Атака:{e.AttackBonus}, Оборона:{e.DefenseBonus}");
        }
    }
}
