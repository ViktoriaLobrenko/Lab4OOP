using System.Collections.Generic;

namespace StarWars.Data.Entities
{
    public class PlayerEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int AccountTypeId { get; set; }
        public int Health { get; set; }
        public int Rating { get; set; }
        public List<int> SkillIds { get; set; } = new List<int>();
        public List<int> EquipmentIds { get; set; } = new List<int>();
    }
}
