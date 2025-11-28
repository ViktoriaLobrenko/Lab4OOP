using StarWars.Data.Entities;
using StarWars.Service.Views;

namespace StarWars.Service.Mappers
{
    public static class PlayerMapper
    {
        public static PlayerView ToView(PlayerEntity e, AccountTypeEntity account)
        {
            if (e == null) return null;
            return new PlayerView
            {
                Id = e.Id,
                Name = e.Name,
                AccountType = account?.Type.ToString(),
                Health = e.Health,
                Rating = e.Rating
            };
        }
    }
}
