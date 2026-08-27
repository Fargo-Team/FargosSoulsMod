using Terraria;
using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace FargowiltasSouls.Core.ItemDropRules.Conditions
{
    public class SlimyBranchDropCondition : IItemDropRuleCondition
    {
        public bool CanDrop(DropAttemptInfo info)
        {
            if (info.IsInSimulation)
                return false;

            Player player = info.player;
            return Main.IsItRaining && player.ZoneSnow && player.ZoneOverworldHeight;
        }

        public bool CanShowItemDropInUI() => false;

        public string GetConditionDescription() => Language.GetTextValue("Mods.FargowiltasSouls.Conditions.SlimyBranchDrop");
    }
}
