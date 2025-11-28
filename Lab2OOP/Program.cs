using System;
using System.Collections.Generic;
using StarWars.Data;
using StarWars.Repository;
using StarWars.Service;
using StarWars.Service.Base;
using StarWars.ConsoleCommands;

class Program
{
    static void Main()
    {
        var db = new StarWarsDbContext();

        // repositories
        var playerRepo = new PlayerRepository(db);
        var skillRepo = new SkillRepository(db);
        var equipRepo = new EquipmentRepository(db);
        var planetRepo = new PlanetRepository(db);
        var relations = new PlayerRelationsRepository(db);

        // services
        IPlayerService playerService = new StarWars.Service.PlayerService(playerRepo, relations, db);
        ISkillService skillService = new SkillService(skillRepo);
        IEquipmentService equipmentService = new EquipmentService(equipRepo);
        IPlanetService planetService = new PlanetService(planetRepo);

        var combat = new CombatService(playerRepo, relations, db);
        var explore = new ExplorationService(playerRepo, planetRepo);

        // commands
        var commands = new List<IConsoleCommand>
        {
            new ListPlayersCommand(playerService),
            new AddPlayerCommand(playerService, db),
            new ListSkillsCommand(skillService),
            new AddSkillCommand(skillService),
            new ListEquipmentsCommand(equipmentService),
            new AddEquipmentCommand(equipmentService),
            new SimulateDuelCommand(combat),
            new ExplorePlanetCommand(explore),
            new HelpCommand(null), 
            new ExitCommand()
        };

        var help = new HelpCommand(commands);
        for (int i = 0; i < commands.Count; i++)
        {
            if (commands[i].Name == "help") { commands[i] = help; break; }
        }

        var dispatcher = new CommandDispatcher(commands);

        Console.WriteLine("=== StarWars Management System — CLI ===");
        Console.WriteLine("Введiть «help», щоб переглянути доступнi команди.\n");

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine();
            try
            {
                dispatcher.Dispatch(input);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка під час виконання команди: {ex.Message}");
            }
        }
    }
}
