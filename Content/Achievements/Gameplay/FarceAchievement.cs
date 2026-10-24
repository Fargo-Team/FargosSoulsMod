using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Gameplay
{
    public class FarceAchievement : ModAchievement
    {
        public override string TextureName => FargoTexture.Content.Achievements.GameplayAchievements.KEY;

        public override int Index => 3;

        public CustomFlagCondition Condition { get; private set; } = new(string.Empty);

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(AchievementCategory.Challenger);

            Condition = AddCondition("FarceAchievementCondition");
        }

        public override Position GetDefaultPosition() => new Before("CHAMPION_OF_TERRARIA");
    }

    public class FarceGlobalItem : GlobalItem
    {
        public static int[] EquippedEnchantArray = ItemID.Sets.Factory.CreateIntSet();
        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            var farce = ModContent.GetInstance<FarceAchievement>();
            if (!farce.Condition.IsCompleted) // break if achievement is already obtained
            {
                if (item.ModItem is BaseEnchant)
                {
                    int forceID = BaseEnchant.Force[item.type];
                    if (forceID == -1)
                        return;
                    int[] enchants = BaseForce.Enchants[forceID];
                    int forceLength = enchants.Length;
                    if (enchants.Contains(item.type))
                        EquippedEnchantArray[forceID]++;

                    //now, why, on God's beautiful green earth, would you do that..
                    if (EquippedEnchantArray[forceID] >= forceLength)
                        farce.Condition.Complete();

                }
            }
        }
    }

    public class FarceModPlayer : ModPlayer
    {
        public override void ResetEffects()
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            foreach (KeyValuePair<int, int[]> pair in BaseForce.Enchants)
                for (int j = 0; j < pair.Value.Length; j++)
                    FarceGlobalItem.EquippedEnchantArray[BaseEnchant.Force[pair.Value[j]]] = 0;
        }
    }
}
