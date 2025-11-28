using System;
using System.Collections.Generic;
using System.Linq;

namespace StarWars.ConsoleCommands
{
    public class CommandDispatcher
    {
        private readonly Dictionary<string, IConsoleCommand> _byName = new Dictionary<string, IConsoleCommand>(StringComparer.OrdinalIgnoreCase);
        private readonly List<IConsoleCommand> _all = new List<IConsoleCommand>();

        public CommandDispatcher(IEnumerable<IConsoleCommand> commands)
        {
            foreach (var c in commands)
            {
                _all.Add(c);
                _byName[c.Name] = c;
                foreach (var a in c.Aliases)
                {
                    if (!_byName.ContainsKey(a)) _byName[a] = c;
                }
            }
        }

        public void Dispatch(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return;
            var parts = SplitArgs(input).ToArray();
            if (parts.Length == 0) return;
            var cmdKey = parts[0];
            if (_byName.TryGetValue(cmdKey, out var cmd))
            {
                cmd.Execute(parts);
            }
            else Console.WriteLine("Команду не знайдено.");
        }

        private static IEnumerable<string> SplitArgs(string input)
        {
            bool inQuotes = false;
            var cur = new System.Text.StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                var ch = input[i];
                if (ch == '\"') { inQuotes = !inQuotes; continue; }
                if (char.IsWhiteSpace(ch) && !inQuotes)
                {
                    if (cur.Length > 0) { yield return cur.ToString(); cur.Clear(); }
                }
                else cur.Append(ch);
            }
            if (cur.Length > 0) yield return cur.ToString();
        }

        public IEnumerable<IConsoleCommand> GetAll() => _all;
    }
}
