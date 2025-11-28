using StarWars.Data.Entities;
using StarWars.Service.Views;

namespace StarWars.Service.Mappers
{
    public static class SkillMapper
    {
        public static SkillView ToView(SkillEntity e)
        {
            if (e == null) return null;
            return new SkillView { Id = e.Id, Name = e.Name, Effect = e.Effect, Power = e.Power };
        }
    }
}
