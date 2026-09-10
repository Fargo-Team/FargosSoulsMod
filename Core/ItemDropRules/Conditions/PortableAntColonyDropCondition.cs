using Terraria;
using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace FargowiltasSouls.Core.ItemDropRules.Conditions
{
    public class PortableAntColonyDropCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (info.IsInSimulation)
                return false;

            Player player = info.player;
            return Sandstorm.Happening && player.ZoneDesert && player.ZoneOverworldHeight;
        }

        public bool CanShowItemDropInUI() => false;

        public string GetConditionDescription() => Language.GetTextValue("Mods.FargowiltasSouls.Conditions.PortableAntColonyDrop");
    }
}
