namespace StarWars.Data.Entities
{
    public enum AccountTypeEnum
    {
        JediOrder,
        GalacticEmpire,
        RebelAlliance,
        BountyHunter,
        Smuggler
    }

    public class AccountTypeEntity
    {
        public int Id { get; set; }
        public AccountTypeEnum Type { get; set; }
        public string Description { get; set; }
    }
}
