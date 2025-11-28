using StarWars.Data.Entities;
using StarWars.Repository.Base;
using System.Collections.Generic;

namespace StarWars.Repository
{
    public interface IPlayerRepository : IRepository<PlayerEntity>
    {
        IEnumerable<PlayerEntity> FindByAccountType(int accountTypeId);
        void UpdateRating(int playerId, int newRating);
    }
}
